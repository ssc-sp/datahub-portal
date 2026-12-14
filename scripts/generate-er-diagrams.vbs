' Create a WScript.Shell object to run the diagram generation script.
Set objShell = CreateObject("WScript.Shell")
Set fileSystem = CreateObject("Scripting.FileSystemObject")

' Resolve the PowerShell script relative to this launcher so it also works when
' the VBS file is started from a directory other than the repository root.
scriptDirectory = fileSystem.GetParentFolderName(WScript.ScriptFullName)
repositoryRoot = fileSystem.GetParentFolderName(scriptDirectory)
powerShellScript = fileSystem.BuildPath(scriptDirectory, "generate-er-diagrams.ps1")

objShell.CurrentDirectory = repositoryRoot
objShell.Run "powershell -NoExit -ExecutionPolicy Bypass -File " & Chr(34) & powerShellScript & Chr(34)
