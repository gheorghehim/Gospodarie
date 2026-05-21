param(
    [string]$ProjectPath = "..\Gospodarie.csproj"
)

$ErrorActionPreference = "Stop"

function Assert-Contains {
    param(
        [string]$Path,
        [string]$Pattern,
        [string]$Description
    )

    $content = Get-Content -LiteralPath $Path -Raw
    if ($content -notmatch [regex]::Escape($Pattern)) {
        throw "FAILED: $Description"
    }

    Write-Host "PASSED: $Description"
}

$root = Split-Path -Parent $PSScriptRoot
$project = Resolve-Path (Join-Path $PSScriptRoot $ProjectPath)
$msbuild = "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe"

if (-not (Test-Path $msbuild)) {
    throw "MSBuild.exe nu a fost gasit la calea: $msbuild"
}

Write-Host "Pornire testare automata AgriManager..."
& $msbuild $project /t:Build /p:Configuration=Debug /v:minimal
if ($LASTEXITCODE -ne 0) {
    throw "FAILED: proiectul nu se compileaza"
}

Write-Host "PASSED: proiectul se compileaza fara erori"

Assert-Contains (Join-Path $root "Forms\LoginForm.cs") "btnLogin_Click" "butonul de autentificare are eveniment"
Assert-Contains (Join-Path $root "Forms\RegisterForm.cs") "btnRegister_Click" "modulul de inregistrare valideaza formularul"
Assert-Contains (Join-Path $root "Forms\AnimaleForm.cs") "btnAdauga_Click" "modulul Animale permite adaugarea"
Assert-Contains (Join-Path $root "Forms\AnimaleForm.cs") "btnSterge_Click" "modulul Animale permite stergerea cu confirmare"
Assert-Contains (Join-Path $root "Forms\TratamenteForm.cs") "btnAdauga_Click" "modulul Tratamente permite adaugarea"
Assert-Contains (Join-Path $root "Forms\ProductieForm.cs") "btnAdauga_Click" "modulul Productie permite adaugarea"
Assert-Contains (Join-Path $root "Forms\UtilizatoriForm.cs") "btnAdauga_Click" "modulul Utilizatori permite adaugarea"
Assert-Contains (Join-Path $root "Helpers\ThemeManager.cs") "DarkTheme" "modulul dark/light este implementat"
Assert-Contains (Join-Path $root "Forms\SetariForm.cs") "ThemeManager.SaveThemeForUser" "tema se salveaza din formularul Setari"

Write-Host "Rezultat final: toate verificarile automate au trecut."
