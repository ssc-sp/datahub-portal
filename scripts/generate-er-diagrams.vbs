' Create a WScript.Shell object to run the diagram generation script.
Set objShell = CreateObject("WScript.Shell")
Set fileSystem = CreateObject("Scripting.FileSystemObject")

' Resolve the PowerShell script relative to this launcher so it also works when
' the VBS file is started from a directory other than the repository root.
scriptDirectory = fileSystem.GetParentFolderName(WScript.ScriptFullName)
repositoryRoot = fileSystem.GetParentFolderName(scriptDirectory)
powerShellScript = fileSystem.BuildPath(scriptDirectory, "generate-er-diagrams.ps1")

objShell.CurrentDirectory = repositoryRoot

includeEntityDocs = MsgBox( _
    "Also generate the individual entity documentation?", _
    vbYesNo + vbQuestion, _
    "Generate ER Diagrams")

command = "powershell -NoExit -ExecutionPolicy Bypass -File " & Chr(34) & powerShellScript & Chr(34)
If includeEntityDocs = vbYes Then
    command = command & " -IncludeEntityDocs"
End If

objShell.Run command
