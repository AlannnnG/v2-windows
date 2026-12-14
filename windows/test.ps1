$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
foreach ($name in 'git.exe','go.exe','ffmpeg.exe','ffprobe.exe') {
    Get-Command $name -ErrorAction Stop | Out-Null
}
go vet ./...
if ($LASTEXITCODE) { throw 'go vet failed' }
$cases = '^Test(Windows.*|InitTwiceIsSafe|InitKeepsExistingRepo|GuidePrintsTheInstructionsInitWrites|ImportSameDisk|ImportNameCollision|ImportOutsideProject|Log|ThreeSaves|SaveCommitsAsV2WithoutAGitIdentity|SaveTitlePromptsModel|SaveStoresStructuredChanges|InitTeachesAgents|DiffServesPosterAndSound|DiffRefusesForgedHashes|PageEditsComments|CommentsReachTheAgentAndCloseOnSave|DiffRefusesOtherSites|BranchesSaveAndSwitch|LocalMerge|RestoreExactAndForwardOnly|RestoreRefusesUnsavedWork|RestoreCorruptObjectChangesNothing|DiffServesVersionsAndRenders|CommandsWorkFromASubfolder)$'
go test ./... -run $cases -count=1 -timeout 15m -v
if ($LASTEXITCODE) { throw 'Windows checks failed' }
