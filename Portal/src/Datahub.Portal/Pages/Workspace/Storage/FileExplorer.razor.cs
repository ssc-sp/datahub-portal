using Datahub.Application.Exceptions;
using Datahub.Application.Services.Publishing;
using Datahub.Core.Data;
using Datahub.Core.Model.Achievements;
using Datahub.Core.Model.Datahub;
using Datahub.Core.Storage;
using Datahub.Portal.Layout;
using Datahub.Portal.Pages.Workspace.Publishing;
using Datahub.Shared.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using MudBlazor;

namespace Datahub.Portal.Pages.Workspace.Storage;

public partial class FileExplorer
{
    [Inject] private IFileTokenService FileTokenService { get; set; } = null!;
    private async Task RefreshStoragePageAsync()
    {
        _lastContainer = Container;
        _downloadError = null;
        _loading = true;
        _fileTiers.Clear();
        _selectedStorageTier = "";
        ++_tierRefreshVersion;
        var refreshVersion = ++_storagePageRefreshVersion;
        var container = Container;
        var folder = _currentFolder;
        StateHasChanged();

        if (_metadataContainer != container)
        {
            _isStorageTierDisabled = false;
            var storageMetadata = await container.StorageManager.GetStorageMetadataAsync(container.Name);
            if (refreshVersion != _storagePageRefreshVersion || container != Container || folder != _currentFolder)
                return;
            StorageAccountMetadata = storageMetadata;
            _metadataContainer = container;
            _isStorageTierDisabled = IsAutoclassEnabled;
        }

        var dfsPage = await container.StorageManager.GetDfsPagesAsync(container.Name, folder, _continuationToken);
        if (refreshVersion != _storagePageRefreshVersion || container != Container || folder != _currentFolder)
            return;

        _continuationToken = dfsPage.ContinuationToken;
        _files = dfsPage.Files;
        _folders = dfsPage.Folders;
        await PopulateFileTiersAsync();
        if (refreshVersion != _storagePageRefreshVersion)
            return;

        _loading = false;

        StateHasChanged();
    }

    protected override async Task OnParametersSetAsync()
    {
        if (_lastContainer != Container)
        {
            try
            {
                await SetCurrentFolder(_root);
            }
            catch (Exception e)
            {
                _failed = true;
                _logger.LogError(e, "Failed to load file explorer");
            }
        }
    }

    private async Task HandleNewFolder(string folderName)
    {
        var newFolderName = folderName.Replace("/", "").Replace("\\", "").Trim();
        var newFolderPath = JoinPath(_currentFolder, newFolderName);
        if (_folders.Contains(newFolderPath))
            return;

        if (!await StorageManager.CreateFolderAsync(ContainerName, _currentFolder, newFolderName))
            return;

        _folders.Add(newFolderPath);

        _folderList = await GetFileCountAsync("/");

        await _telemetryService.LogTelemetryEvent(TelemetryEvents.UserCreateFolder);
    }

    private async Task HandleFilesDelete(string fileName)
    {
        // If a single filename is provided, add it to the selected items
        if (!string.IsNullOrWhiteSpace(fileName))
        {
            _selectedItems.Add(fileName);
        }
        var toBeDeleted = _selectedItems.Where(x => x != _currentFolder).ToList();

        // Ensure there are selected items to delete
        if (toBeDeleted == null || !toBeDeleted.Any())
            return;

        var fileCount = toBeDeleted.Count;
        var message = string.Format(Localizer["You are about to delete {0} files. Are you sure?"], fileCount);
        if (fileCount == 1)
        {
            message = string.Format(Localizer["Are you sure you want to delete file {0}?"].ToString(), fileName);
        }
        if (!await _jsRuntime.InvokeAsync<bool>("confirm", message))
            return;

        foreach (var selectedFile in toBeDeleted)
        {
            if (!await StorageManager.DeleteFileAsync(ContainerName, JoinPath(_currentFolder, selectedFile)))
                continue;

            _files?.RemoveAll(f => f.name.Equals(selectedFile, StringComparison.OrdinalIgnoreCase));
        }

        // Clear selected items and reset to the current folder
        _selectedItems = new HashSet<string> { _currentFolder };
        await _telemetryService.LogTelemetryEvent(TelemetryEvents.UserDeleteFile);
    }


    private async Task HandleFileItemDrop(string folder, string fileName)
    {
        if (string.IsNullOrWhiteSpace(folder) || string.IsNullOrWhiteSpace(fileName))
            return;

        var oldFileName = JoinPath(_currentFolder, fileName);
        var newFileName = JoinPath(folder, fileName);

        var (_, allowOverride) = await VerifyOverwrite(newFileName);
        if (!allowOverride)
            return;

        if (!await StorageManager.RenameFileAsync(ContainerName, oldFileName, newFileName))
            return;

        _files.RemoveAll(f => f.name == fileName);
    }

    private async Task HandleFileRename(string fileRename)
    {
        if (string.IsNullOrWhiteSpace(fileRename))
            return;

        var currentFileName = GetFileName(_selectedItem);

        var oldFileName = JoinPath(_currentFolder, currentFileName);
        var newFileName = JoinPath(_currentFolder, fileRename);

        var (fileExists, allowOverride) = await VerifyOverwrite(newFileName);
        if (!allowOverride)
            return;

        if (!await StorageManager.RenameFileAsync(ContainerName, oldFileName, newFileName))
            return;

        if (fileExists)
        {
            _files.RemoveAll(f => f.name == fileRename);
        }

        var targetFile = _files.FirstOrDefault(f => f.name == currentFileName);
        if (targetFile is not null)
            targetFile.name = fileRename;
        _selectedItems = new HashSet<string> { fileRename };
        await HandleStorageTierChanged("");
    }

    private async Task HandleDeleteFolder()
    {
        var folderName = _selectedItems?.FirstOrDefault();
        if (folderName is null)
        {
            folderName = _currentFolder;
        }

        if (folderName.Length < _currentFolder.Length)  // delete from inside folder
        {
            folderName = _currentFolder;
        }

        var folderNameOnly = folderName.TrimEnd('/').Split('/').Last();

        var message = string.Format(Localizer["Are you sure you want to delete folder {0}?"], folderNameOnly);

        if (!await _jsRuntime.InvokeAsync<bool>("confirm", message))
            return;

        if (!await StorageManager.DeleteFolderAsync(ContainerName, folderName))
            return;

        if (folderName == _currentFolder)
        {
            await SetCurrentFolder(GetDirectoryName(_currentFolder));
        }
        else
        {
            _folders.Remove(folderName);
        }
        StateHasChanged();
    }

    private async Task<(bool FileExists, bool AllowOverride)> VerifyOverwrite(string filePath)
    {
        if (!await StorageManager.FileExistsAsync(ContainerName, filePath))
            return (false, true);

        var allowOverride = await _jsRuntime.InvokeAsync<bool>("confirm",
            string.Format(Localizer["File '{0}' already exists. Do you want to overwrite it?"], filePath));

        return (true, allowOverride);
    }

    private string JoinPath(string folder, string fileName)
    {
        var splitPath = (folder ?? "").Split('/', StringSplitOptions.RemoveEmptyEntries).ToList();
        splitPath.Add(fileName);
        return string.Join("/", splitPath);
    }

    private bool CheckAcceptedFileExtension(IBrowserFile browserFile)
    {
        var blockedExtensions = _config.StorageConfiguration.BlockedFileExtensionCollection;
        var filename = browserFile.Name;
        var extension = Path.GetExtension(filename)?.ToLowerInvariant();

        return !blockedExtensions.Contains(extension);
    }

    private static string GenerateUploadBatchId() => Guid.NewGuid().ToString();

    private async Task UploadFile(IBrowserFile browserFile, string folder, string uploadBatchId)
    {
        if (browserFile == null)
            return;

        var isAccepted = CheckAcceptedFileExtension(browserFile);
        if (!isAccepted)
        {
            _blockedFiles.Add(browserFile.Name);
            return;
        }

        var newFilePath = JoinPath(folder, browserFile.Name);

        var (fileExists, allowOverride) = await VerifyOverwrite(newFilePath);
        if (!allowOverride)
            return;

        var fileMetadata = new PortalFileMetadata
        {
            id = Guid.NewGuid().ToString(),
            createdby = PortalUser.Email,
            folderpath = folder,
            filename = browserFile.Name,
            filesize = browserFile.Size.ToString(),
            uploadStatus = FileUploadStatus.SelectedToUpload,
            bytesToUpload = browserFile.Size,
            createdts = DateTime.UtcNow,
            lastmodifiedts = DateTime.UtcNow,
            uploadBatchId = uploadBatchId,
            BrowserFile = browserFile
        };

        lock (this)
        {
            _uploadingFiles.Add(fileMetadata);
        }

        _ = InvokeAsync(async () =>
        {
            var succeeded = await StorageManager.UploadFileAsync(ContainerName, fileMetadata, uploadedBytes =>
            {
                fileMetadata.uploadedBytes = uploadedBytes;
                _ = InvokeAsync(StateHasChanged);
            });

            lock (this)
            {
                _uploadingFiles.Remove(fileMetadata);
                if (!_uploadingFiles.Any())
                {
                    _uploadingFiles = new();
                }
            }

            if (folder == _currentFolder)
            {
                if (succeeded)
                {
                    if (fileExists)
                    {
                        _files.RemoveAll(f => f.name == fileMetadata.name);
                    }

                    _files.Add(fileMetadata);
                }
            }

            await InvokeAsync(StateHasChanged);
        });
    }

    private async Task HandleFileDownload(string filename)
    {
        _downloadError = null;
        try
        {
            var uri = await StorageManager!.DownloadFileAsync(ContainerName, JoinPath(_currentFolder, filename), PortalUser.Email, FileTokenService);
            await _module.InvokeVoidAsync("downloadFile", uri.ToString());
        }
        catch (StorageTierChangeException ex) { _downloadError = Localizer[ex.Message]; }
        catch { _downloadError = Localizer["Unable to download file. Please try again."]; }
    }

    private async Task HandlePublishFiles(IEnumerable<FileMetadata> files)
    {
        // READD
        //if (!_config.CkanConfiguration.IsFeatureEnabled)
        //{
        //    Console.WriteLine("im the problem its me");
        //    await Task.CompletedTask;
        //    return;
        //}

        var dialogParams = new DialogParameters<PublishNewDatasetDialog>
        {
            { x => x.IsFileExplorerDialog, true },
            { x => x.WorkspaceId, ProjectId },
            { x => x.Files, files }
        };

        var options = new DialogOptions() { MaxWidth = MaxWidth.Medium, FullWidth = true, CloseOnEscapeKey = true };

        var dialog =
            await _dialogService.ShowAsync<PublishNewDatasetDialog>(Localizer["Add Files To Dataset"], dialogParams,
                options);
        var result = await dialog.Result;

        if (!result.Canceled)
        {
            // if adding to an existing submission, result.Data will have that submission
            var submission = result.Data as OpenDataSubmission;
            if (submission == null)
            {
                // if creating a new one, result.Data will have the basic info to create it
                var submissionInfo = result.Data as OpenDataSubmissionBasicInfo;
                if (submissionInfo == null)
                {
                    throw new OpenDataPublishingException("Could not get submission information");
                }

                submission = await _publishingService.CreateOpenDataSubmission(submissionInfo);
            }

            // if it's still null here, something has gone wrong
            if (submission == null)
            {
                throw new OpenDataPublishingException("No available submission provided or created");
            }

            await _publishingService.AddFilesToSubmission(submission, files, Container.Id, ContainerName);

            _navManager.NavigateTo(
                $"/{PageRoutes.WorkspacePrefix}/{ProjectAcronym}/{WorkspaceSidebar.SectionViews.Publishing}/{submission.Id}");
        }

        await Task.CompletedTask;
    }

    private string GetDirectoryName(string path)
    {
        var lastIndex = path.TrimEnd('/').LastIndexOf("/", StringComparison.Ordinal);
        return lastIndex == -1 ? "/" : path[..lastIndex] + "/";
    }

    public static string GetFileName(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;

        var lastIndex = path.TrimEnd('/').LastIndexOf("/", StringComparison.Ordinal);
        return lastIndex == -1 ? path : path[(lastIndex + 1)..];
    }

    private async Task SetCurrentFolder(string folderName)
    {
        _currentFolder = folderName;
        _selectedItems = new HashSet<string> { folderName };
        await RefreshStoragePageAsync();
    }

    private async Task UploadFiles(InputFileChangeEventArgs e)
    {
        await UploadFiles(e, _currentFolder);
    }

    private async Task UploadFiles(InputFileChangeEventArgs e, string folderName)
    {
        var uploadBatchId = GenerateUploadBatchId();

        foreach (var browserFile in e.GetMultipleFiles())
        {
            await UploadFile(browserFile, folderName, uploadBatchId);
        }

        await _telemetryService.LogTelemetryEvent(TelemetryEvents.UserUploadFile);

        // refresh ui
        await InvokeAsync(StateHasChanged);
    }

    private void HandleFileSelectionClick(string filename)
    {
        _selectedItems.RemoveWhere(i => i.EndsWith("/", StringComparison.InvariantCulture));
        _selectedStorageTier = _selectedItems.Count > 0 ? "" : GetStorageTierFor(filename);

        if (_selectedItems.Contains(filename))
        {
            _selectedItems.Remove(filename);
        }
        else
        {
            _selectedItems.Add(filename);
        }
    }

    private void HandleClickingFileItem(string filename)
    {
        _selectedItems = new HashSet<string> { filename };
        _selectedStorageTier = GetStorageTierFor(filename);
    }
}
