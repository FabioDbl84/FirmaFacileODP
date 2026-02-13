# Firma Facile ODP Servizi

Applicazione Windows per la firma digitale P7M multipla e automatizzata con smart card.

## ?? Caratteristiche Principali

- **Firma multipla automatica**: Seleziona più file e firmali tutti in una volta
- **Supporto smart card**: Utilizza certificati di sottoscrizione da smart card
- **Interfaccia semplice**: Drag & drop dei file da firmare
- **Firma CAdES-BES**: Conforme agli standard europei eIDAS
- **Processo silente**: Un solo inserimento PIN per tutte le firme

## ?? Requisiti

- Windows 10/11
- .NET 8.0 Runtime
- Smart card con certificato di firma digitale
- Lettore smart card configurato

## ?? Installazione

1. Scarica l'ultima release dal repository
2. Estrai i file in una cartella
3. Assicurati di avere installato [.NET 8.0 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)
4. Esegui `Firma Facile ODP Servizi.exe`

## ?? Utilizzo

1. **Seleziona il certificato**: Scegli il certificato dalla lista (il primo viene selezionato automaticamente)
2. **Aggiungi file**: Clicca "Aggiungi File" e seleziona uno o più file da firmare
3. **Firma**: Clicca "Firma" per avviare il processo
4. **Inserisci PIN**: Il sistema richiederà il PIN della smart card una sola volta
5. **Completamento**: Riceverai un report con l'esito della firma

### Funzionalità Avanzate

- **Rimozione file**: Seleziona file nella lista e premi CANC per rimuoverli
- **Aggiorna certificati**: Clicca "Aggiorna" per ricaricare i certificati disponibili
- **Selezione multipla**: Usa Ctrl+Click o Shift+Click per selezionare più file

## ?? Sicurezza

- Il PIN non viene mai memorizzato dall'applicazione
- Il certificato viene caricato solo al momento della firma
- Supporto solo per certificati di sottoscrizione (Non Repudiation)
- Validazione automatica della validità temporale dei certificati

## ?? Formato File

I file firmati vengono salvati con estensione `.p7m` nella stessa cartella del file originale.
Il formato utilizzato è CAdES-BES (CMS Advanced Electronic Signatures - Basic Electronic Signature).

### Standard Supportati

- PKCS#7/CMS
- CAdES-BES
- SHA-256 digest algorithm
- RSA signature

## ??? Sviluppo

### Tecnologie Utilizzate

- .NET 8.0
- Windows Forms
- System.Security.Cryptography
- System.Security.Cryptography.Pkcs

### Build

```bash
dotnet build
```

### Publish

```bash
dotnet publish -c Release -r win-x64 --self-contained false
```

## ?? Licenza

Copyright © ODP Servizi 2025

## ?? Contributi

I contributi sono benvenuti! Per favore:

1. Fork del repository
2. Crea un branch per la tua feature (`git checkout -b feature/AmazingFeature`)
3. Commit delle modifiche (`git commit -m 'Add some AmazingFeature'`)
4. Push al branch (`git push origin feature/AmazingFeature`)
5. Apri una Pull Request

## ?? Supporto

Per problemi o domande, apri un issue su GitHub.

## ?? Note

- Testato con smart card CNS italiane
- Compatibile con i principali lettori smart card
- Verificare la compatibilità del driver della smart card con Windows

## ?? Changelog

### v1.0.0 (2025)
- Prima release
- Firma multipla automatizzata
- Supporto CAdES-BES
- Interfaccia utente intuitiva
