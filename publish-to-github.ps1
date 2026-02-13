# Script per pubblicare su GitHub
# Firma Facile ODP Servizi

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Pubblicazione su GitHub" -ForegroundColor Cyan
Write-Host "Firma Facile ODP Servizi" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Verifica se Git è installato
$gitInstalled = Get-Command git -ErrorAction SilentlyContinue
if (-not $gitInstalled) {
    Write-Host "ERRORE: Git non è installato!" -ForegroundColor Red
    Write-Host "Scarica Git da: https://git-scm.com/download/win" -ForegroundColor Yellow
    exit 1
}

Write-Host "1. Inizializzazione repository Git..." -ForegroundColor Green
git init

Write-Host ""
Write-Host "2. Aggiunta file al repository..." -ForegroundColor Green
git add .

Write-Host ""
Write-Host "3. Primo commit..." -ForegroundColor Green
git commit -m "Initial commit - Firma Facile ODP Servizi v1.0"

Write-Host ""
Write-Host "4. Rinomina branch in 'main'..." -ForegroundColor Green
git branch -M main

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "PROSSIMI PASSI:" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. Vai su GitHub.com e crea un nuovo repository" -ForegroundColor White
Write-Host "   Nome suggerito: firma-facile-odp-servizi" -ForegroundColor Gray
Write-Host ""
Write-Host "2. NON aggiungere README, .gitignore o licenza (già presenti)" -ForegroundColor White
Write-Host ""
Write-Host "3. Copia l'URL del repository (es: https://github.com/tuousername/firma-facile-odp-servizi.git)" -ForegroundColor White
Write-Host ""
Write-Host "4. Esegui questi comandi (sostituisci URL con il tuo):" -ForegroundColor White
Write-Host ""
Write-Host "   git remote add origin https://github.com/TUOUSERNAME/TUOREPOSITORY.git" -ForegroundColor Cyan
Write-Host "   git push -u origin main" -ForegroundColor Cyan
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Chiedi se vuoi procedere con il push
Write-Host "Hai già creato il repository su GitHub? (S/N)" -ForegroundColor Yellow
$risposta = Read-Host

if ($risposta -eq "S" -or $risposta -eq "s") {
    Write-Host ""
    Write-Host "Inserisci l'URL del repository GitHub:" -ForegroundColor Yellow
    $repoUrl = Read-Host
    
    if ($repoUrl) {
        Write-Host ""
        Write-Host "5. Collegamento al repository remoto..." -ForegroundColor Green
        git remote add origin $repoUrl
        
        Write-Host ""
        Write-Host "6. Push al repository..." -ForegroundColor Green
        git push -u origin main
        
        Write-Host ""
        Write-Host "========================================" -ForegroundColor Cyan
        Write-Host "PUBBLICAZIONE COMPLETATA!" -ForegroundColor Green
        Write-Host "========================================" -ForegroundColor Cyan
        Write-Host ""
        Write-Host "Il progetto è stato pubblicato su:" -ForegroundColor White
        Write-Host $repoUrl -ForegroundColor Cyan
    } else {
        Write-Host "URL non valido. Esegui manualmente i comandi sopra." -ForegroundColor Yellow
    }
} else {
    Write-Host ""
    Write-Host "Ok! Segui i passi sopra quando avrai creato il repository." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Script completato!" -ForegroundColor Green
