# Kiểm tra biên dịch code C# của game khi máy không cài Unity.
# Dùng bản tham chiếu UnityEngine/UnityEditor từ NuGet, nên chỉ bắt lỗi biên dịch (sai tên, sai kiểu, sai mức
# truy cập); không chạy game và không thay cho CatTanks > Validate Port trong Unity.
#
#   powershell -File Tools/TypeCheck/check.ps1
#
# Assembly Editor có sẵn vài lỗi do bản tham chiếu thiếu API của package (2D Sprite, MCP, Unity 2022). Chúng nằm
# trong editor/known-errors.txt và không tính là hỏng; lỗi nào ngoài danh sách đó mới làm script thất bại.
$root = $PSScriptRoot
$failed = $false

function Get-BuildErrors([string]$project) {
    $output = & dotnet build (Join-Path $root $project) -nologo -v q --configfile (Join-Path $root 'nuget.config') | ForEach-Object { "$_" }
    $output |
        Where-Object { $_ -match ': error ' } |
        ForEach-Object { ($_ -replace ' \[.*$', '') -replace '^.*[\\/]Assets[\\/]', '' } |
        Sort-Object -Unique
}

foreach ($project in 'player/Player.csproj', 'runtime-editor/RuntimeEditor.csproj') {
    $errors = @(Get-BuildErrors $project)
    Write-Host ("{0}: {1} errors" -f $project, $errors.Count)
    $errors | ForEach-Object { Write-Host "  $_" }
    if ($errors.Count -gt 0) { $failed = $true }
}

$known = @(Get-Content (Join-Path $root 'editor/known-errors.txt') | Where-Object { $_ })
$editor = @(Get-BuildErrors 'editor/Editor.csproj' | ForEach-Object { $_ -replace '\(\d+,\d+\)', '' } | Sort-Object -Unique)
$new = @($editor | Where-Object { $known -notcontains $_ })
Write-Host ("editor/Editor.csproj: {0} new errors ({1} known)" -f $new.Count, ($editor.Count - $new.Count))
$new | ForEach-Object { Write-Host "  $_" }
if ($new.Count -gt 0) { $failed = $true }

if ($failed) { exit 1 }
Write-Host 'OK'
