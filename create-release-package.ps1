# Script per creare il pacchetto di rilascio
# Firma Facile ODP Servizi

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Creazione Pacchetto Release" -ForegroundColor Cyan
Write-Host "Firma Facile ODP Servizi v1.0.0" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$version = "1.0.0"
$releaseFolder = "release-v$version"
$zipFileName = "FirmaFacileODPServizi-v$version-Windows-x64.zip"

# Pulisci cartelle precedenti
if (Test-Path $releaseFolder) {
    Write-Host "Rimozione cartella release precedente..." -ForegroundColor Yellow
    Remove-Item $releaseFolder -Recurse -Force
}

if (Test-Path $zipFileName) {
    Write-Host "Rimozione pacchetto zip precedente..." -ForegroundColor Yellow
    Remove-Item $zipFileName -Force
}

Write-Host ""
Write-Host "1. Creazione cartella release..." -ForegroundColor Green
New-Item -ItemType Directory -Path $releaseFolder | Out-Null

Write-Host "2. Copia file eseguibile..." -ForegroundColor Green
Copy-Item "publish-standalone\Firma Facile ODP Servizi.exe" -Destination $releaseFolder

Write-Host "3. Creazione file README per la release..." -ForegroundColor Green
$readmeContent = @"
# Firma Facile ODP Servizi v$version

## ?? Installazione Rapida

1. Estrai il file ZIP
2. Esegui ``Firma Facile ODP Servizi.exe``
3. Inserisci la smart card e inizia a firmare!

## ?? Requisiti di Sistema

- **Sistema Operativo**: Windows 10 o Windows 11 (64-bit)
- **Smart Card**: Certificato di firma digitale valido
- **Lettore**: Lettore smart card configurato e funzionante
- **.NET Runtime**: **NON RICHIESTO** (già incluso nell'applicazione)

## ?? Utilizzo

### Primo Avvio
1. Assicurati che la smart card sia inserita nel lettore
2. Apri l'applicazione
3. Seleziona il certificato dalla lista (il primo viene selezionato automaticamente)

### Firmare i File
1. Clicca **"Aggiungi File"** per selezionare uno o più file da firmare
2. I file vengono aggiunti alla lista
3. Clicca **"Firma"** per avviare il processo
4. Inserisci il PIN quando richiesto dal sistema
5. Attendi il completamento e controlla il report finale

### Funzionalità Avanzate
- **Rimuovi file**: Seleziona file nella lista e premi CANC
- **Aggiorna certificati**: Clicca "Aggiorna" per ricaricare i certificati
- **Selezione multipla**: Usa Ctrl+Click per selezionare più file contemporaneamente

## ?? Formato Firma

- **Formato**: P7M (CAdES-BES)
- **Algoritmo**: SHA-256
- **Standard**: Conforme eIDAS
- **Ubicazione**: I file firmati vengono salvati nella stessa cartella con estensione ``.p7m``

## ?? Esempio

File originale: ``documento.pdf``
File firmato: ``documento.pdf.p7m``

## ?? Note Importanti

- Il PIN non viene mai memorizzato dall'applicazione
- Ogni sessione di firma richiede un solo inserimento del PIN
- Supporta solo certificati di sottoscrizione (Non Repudiation)
- I certificati scaduti non vengono visualizzati

## ?? Risoluzione Problemi

### La smart card non viene rilevata
- Verifica che il lettore sia collegato e funzionante
- Controlla che i driver della smart card siano installati
- Prova a riavviare l'applicazione dopo aver inserito la smart card

### Nessun certificato disponibile
- Verifica che la smart card contenga un certificato di firma valido
- Controlla che il certificato non sia scaduto
- Clicca "Aggiorna" per ricaricare la lista

### Errore durante la firma
- Verifica che il file non sia già aperto da un'altra applicazione
- Controlla di avere i permessi di scrittura nella cartella del file
- Assicurati che lo spazio su disco sia sufficiente

## ?? Supporto

Per problemi o domande:
- GitHub Issues: https://github.com/FabioDbl84/FirmaFacileODP/issues
- Email: support@odpservizi.it

## ?? Licenza

Copyright © ODP Servizi 2025
Tutti i diritti riservati.

---

**Versione**: $version
**Data Release**: $(Get-Date -Format "dd/MM/yyyy")
**Piattaforma**: Windows x64
"@

$readmeContent | Out-File -FilePath "$releaseFolder\README.txt" -Encoding UTF8

Write-Host "4. Creazione file LICENZA..." -ForegroundColor Green
$licenseContent = @"
Copyright (c) 2025 ODP Servizi

Tutti i diritti riservati.

Questo software è fornito "così com'è", senza garanzie di alcun tipo,
espresse o implicite, incluse, ma non limitate a, garanzie di commerciabilità,
idoneità per uno scopo particolare e non violazione.

In nessun caso gli autori o i titolari del copyright saranno responsabili
per qualsiasi reclamo, danno o altra responsabilità, sia in un'azione
contrattuale, illecito o altro, derivante da, fuori o in connessione con
il software o l'uso o altre operazioni nel software.
"@

$licenseContent | Out-File -FilePath "$releaseFolder\LICENSE.txt" -Encoding UTF8

Write-Host "5. Creazione archivio ZIP..." -ForegroundColor Green
Compress-Archive -Path "$releaseFolder\*" -DestinationPath $zipFileName -CompressionLevel Optimal

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "PACCHETTO CREATO CON SUCCESSO!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "?? File creato: $zipFileName" -ForegroundColor White
Write-Host "?? Dimensione: $((Get-Item $zipFileName).Length / 1MB) MB" -ForegroundColor Gray
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "PROSSIMI PASSI:" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. Vai su: https://github.com/FabioDbl84/FirmaFacileODP/releases/new" -ForegroundColor White
Write-Host ""
Write-Host "2. Compila i campi:" -ForegroundColor White
Write-Host "   - Tag: v$version" -ForegroundColor Gray
Write-Host "   - Titolo: Firma Facile ODP Servizi v$version" -ForegroundColor Gray
Write-Host "   - Descrizione: (vedi sotto)" -ForegroundColor Gray
Write-Host ""
Write-Host "3. Trascina il file ZIP nell'area 'Attach binaries'" -ForegroundColor White
Write-Host ""
Write-Host "4. Clicca 'Publish release'" -ForegroundColor White
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "DESCRIZIONE RELEASE SUGGERITA:" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$releaseDescription = @"
## ?? Prima Release!

Benvenuti alla prima versione ufficiale di **Firma Facile ODP Servizi**!

### ? Caratteristiche Principali

- ? Firma digitale multipla automatizzata
- ? Supporto smart card con certificati di sottoscrizione
- ? Formato P7M (CAdES-BES) conforme eIDAS
- ? Interfaccia semplice e intuitiva
- ? Processo silente con un solo inserimento PIN
- ? Nessuna installazione richiesta

### ?? Download

**FirmaFacileODPServizi-v$version-Windows-x64.zip** (153 MB)
- Versione standalone per Windows 10/11 (64-bit)
- Non richiede .NET Runtime
- Pronto per l'uso immediato

### ?? Requisiti

- Windows 10 o Windows 11 (64-bit)
- Smart card con certificato di firma digitale
- Lettore smart card configurato

### ?? Installazione

1. Scarica il file ZIP
2. Estrai in una cartella
3. Esegui **Firma Facile ODP Servizi.exe**
4. Inizia a firmare!

### ?? Documentazione

Per maggiori informazioni, consulta il [README](https://github.com/FabioDbl84/FirmaFacileODP#readme) del progetto.

### ?? Segnalazione Bug

Hai trovato un problema? [Apri un issue](https://github.com/FabioDbl84/FirmaFacileODP/issues)

---

**Data Release**: $(Get-Date -Format "dd MMMM yyyy")
**Piattaforma**: Windows x64
**Licenza**: Copyright © ODP Servizi 2025
"@

Write-Host $releaseDescription -ForegroundColor Gray
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "?? Suggerimento: Copia la descrizione sopra per la release!" -ForegroundColor Yellow
Write-Host ""
Write-Host "Vuoi aprire la pagina di creazione release ora? (S/N)" -ForegroundColor Yellow
$risposta = Read-Host

if ($risposta -eq "S" -or $risposta -eq "s") {
    Start-Process "https://github.com/FabioDbl84/FirmaFacileODP/releases/new"
    Write-Host ""
    Write-Host "? Pagina aperta nel browser!" -ForegroundColor Green
}

Write-Host ""
Write-Host "Script completato!" -ForegroundColor Green
Write-Host ""
