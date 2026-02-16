using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;

namespace FirmaFacileODP
{
    public partial class Form1 : Form
    {
        private List<CertificatoInfo> certificatiDisponibili = new List<CertificatoInfo>();

        public Form1()
        {
            InitializeComponent();
            CaricaCertificati();
        }

        private class CertificatoInfo
        {
            public string Thumbprint { get; set; } = string.Empty;
            public string DisplayName { get; set; } = string.Empty;
        }

        private void CaricaCertificati()
        {
            try
            {
                comboBoxCertificati.Items.Clear();
                certificatiDisponibili.Clear();

                using (var store = new X509Store(StoreName.My, StoreLocation.CurrentUser))
                {
                    store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

                    int certificatiScaduti = 0;
                    List<string> certificatiScadutiDettagli = new List<string>();

                    foreach (X509Certificate2 cert in store.Certificates)
                    {
                        if (cert.HasPrivateKey)
                        {
                            bool isCertificatoDiSottoscrizione = false;
                            foreach (X509Extension extension in cert.Extensions)
                            {
                                if (extension is X509KeyUsageExtension keyUsage)
                                {
                                    if ((keyUsage.KeyUsages & X509KeyUsageFlags.NonRepudiation) != 0)
                                    {
                                        isCertificatoDiSottoscrizione = true;
                                        break;
                                    }
                                }
                            }

                            if (isCertificatoDiSottoscrizione)
                            {
                                // Verifica se il certificato è scaduto
                                if (cert.NotAfter < DateTime.Now)
                                {
                                    certificatiScaduti++;
                                    string nomeUtente = cert.GetNameInfo(X509NameType.SimpleName, false);
                                    certificatiScadutiDettagli.Add($"- {nomeUtente} (Scaduto il: {cert.NotAfter:dd/MM/yyyy})");
                                }
                                // Certificato valido
                                else if (cert.NotBefore <= DateTime.Now && cert.NotAfter >= DateTime.Now)
                                {
                                    var certInfo = new CertificatoInfo
                                    {
                                        Thumbprint = cert.Thumbprint,
                                        DisplayName = $"{cert.GetNameInfo(X509NameType.SimpleName, false)} - Scadenza: {cert.NotAfter:dd/MM/yyyy}"
                                    };
                                    
                                    // Aggiungi indicatore se sta per scadere (meno di 30 giorni)
                                    TimeSpan tempoRimanente = cert.NotAfter - DateTime.Now;
                                    if (tempoRimanente.TotalDays <= 30)
                                    {
                                        certInfo.DisplayName += $" ?? (Scade tra {(int)tempoRimanente.TotalDays} giorni)";
                                    }
                                    
                                    certificatiDisponibili.Add(certInfo);
                                    comboBoxCertificati.Items.Add(certInfo.DisplayName);
                                }
                            }
                        }
                    }

                    // Mostra avviso se ci sono certificati scaduti
                    if (certificatiScaduti > 0)
                    {
                        string messaggio = $"?? ATTENZIONE ??\n\n";
                        messaggio += $"Trovati {certificatiScaduti} certificato/i di firma SCADUTO/I:\n\n";
                        messaggio += string.Join("\n", certificatiScadutiDettagli);
                        messaggio += "\n\nQuesti certificati non sono stati caricati nella lista.\n";
                        messaggio += "Contattare il fornitore del certificato per il rinnovo.";
                        
                        MessageBox.Show(messaggio, "Certificati Scaduti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                if (comboBoxCertificati.Items.Count > 0)
                {
                    comboBoxCertificati.SelectedIndex = 0;
                    
                    // Controlla se il certificato selezionato sta per scadere
                    var certSelezionato = certificatiDisponibili[0];
                    var cert = CaricaCertificatoDaThumbprint(certSelezionato.Thumbprint);
                    if (cert != null)
                    {
                        TimeSpan tempoRimanente = cert.NotAfter - DateTime.Now;
                        if (tempoRimanente.TotalDays <= 7)
                        {
                            MessageBox.Show($"?? URGENTE ??\n\nIl certificato selezionato scadrà tra {(int)tempoRimanente.TotalDays} giorni!\n\nData scadenza: {cert.NotAfter:dd/MM/yyyy}\n\nSi consiglia di rinnovarlo al più presto.",
                                "Certificato in Scadenza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Nessun certificato di sottoscrizione valido trovato.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore durante il caricamento dei certificati:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFile_Click(object sender, EventArgs e)
        {
            openFileDialog1.Multiselect = true;
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                int filesAdded = 0;
                int filesDuplicate = 0;

                foreach (string filePath in openFileDialog1.FileNames)
                {
                    if (!listBox1.Items.Contains(filePath))
                    {
                        listBox1.Items.Add(filePath);
                        filesAdded++;
                    }
                    else
                    {
                        filesDuplicate++;
                    }
                }

                if (filesDuplicate > 0)
                {
                    MessageBox.Show($"{filesDuplicate} file già presenti nella lista sono stati ignorati.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnFirma_Click(object sender, EventArgs e)
        {
            try
            {
                if (listBox1.Items.Count == 0)
                {
                    MessageBox.Show("Nessun file da firmare. Aggiungere file alla lista.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (comboBoxCertificati.SelectedIndex == -1)
                {
                    MessageBox.Show("Selezionare un certificato dalla lista.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string thumbprint = certificatiDisponibili[comboBoxCertificati.SelectedIndex].Thumbprint;
                X509Certificate2? certificato = CaricaCertificatoDaThumbprint(thumbprint);

                if (certificato == null)
                {
                    MessageBox.Show("Impossibile caricare il certificato selezionato.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Verifica validità certificato prima della firma
                if (certificato.NotAfter < DateTime.Now)
                {
                    MessageBox.Show("? CERTIFICATO SCADUTO ?\n\nIl certificato selezionato è scaduto il " + 
                        $"{certificato.NotAfter:dd/MM/yyyy}\n\nImpossibile procedere con la firma.\n\nContattare il fornitore per il rinnovo.",
                        "Certificato Non Valido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (certificato.NotBefore > DateTime.Now)
                {
                    MessageBox.Show("? CERTIFICATO NON ANCORA VALIDO ?\n\nIl certificato selezionato sarà valido dal " + 
                        $"{certificato.NotBefore:dd/MM/yyyy}\n\nImpossibile procedere con la firma.",
                        "Certificato Non Valido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Avviso se il certificato sta per scadere
                TimeSpan tempoRimanente = certificato.NotAfter - DateTime.Now;
                if (tempoRimanente.TotalDays <= 15)
                {
                    var result = MessageBox.Show(
                        $"?? ATTENZIONE ??\n\n" +
                        $"Il certificato scadrà tra {(int)tempoRimanente.TotalDays} giorni!\n" +
                        $"Data scadenza: {certificato.NotAfter:dd/MM/yyyy}\n\n" +
                        $"Vuoi continuare con la firma?",
                        "Certificato in Scadenza",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);
                    
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }

                // Verifica se ci sono file .p7m nella lista
                bool haP7mFiles = false;
                foreach (string filePath in listBox1.Items)
                {
                    if (Path.GetExtension(filePath).ToLower() == ".p7m")
                    {
                        haP7mFiles = true;
                        break;
                    }
                }

                // Chiedi modalità di salvataggio solo se ci sono file .p7m
                bool sovrascrivi = false;
                if (haP7mFiles)
                {
                    var resultSalvataggio = MessageBox.Show(
                        "?? Alcuni file sono già firmati (.p7m)\n\n" +
                        "Come vuoi salvare i file .p7m già firmati?\n\n" +
                        "• SÌ = Sostituisci file originali\n" +
                        "• NO = Crea copia con suffisso (nome_firmato.p7m)\n" +
                        "• ANNULLA = Interrompi operazione",
                        "File P7M Rilevati",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (resultSalvataggio == DialogResult.Cancel)
                    {
                        return;
                    }

                    sovrascrivi = resultSalvataggio == DialogResult.Yes;
                }

                int fileFirmati = 0;
                int fileErrori = 0;
                List<string> errori = new List<string>();

                foreach (string filePath in listBox1.Items)
                {
                    try
                    {
                        if (!File.Exists(filePath))
                        {
                            errori.Add($"{Path.GetFileName(filePath)}: File non trovato");
                            fileErrori++;
                            continue;
                        }

                        string fileOutput = GeneraNomeFileOutput(filePath, sovrascrivi);
                        
                        // Verifica se il file di output esiste già (solo per file .p7m in modalità copia)
                        if (File.Exists(fileOutput) && !sovrascrivi && Path.GetExtension(filePath).ToLower() == ".p7m")
                        {
                            errori.Add($"{Path.GetFileName(filePath)}: File firmato già esistente");
                            fileErrori++;
                            continue;
                        }

                        FirmaFileCAdES(filePath, fileOutput, certificato);
                        fileFirmati++;
                    }
                    catch (Exception ex)
                    {
                        errori.Add($"{Path.GetFileName(filePath)}: {ex.Message}");
                        fileErrori++;
                    }
                }

                string messaggio = $"Firma completata!\n\nFile firmati: {fileFirmati}";
                if (fileErrori > 0)
                {
                    messaggio += $"\nFile con errori: {fileErrori}\n\nDettagli errori:\n" + string.Join("\n", errori);
                }

                MessageBox.Show(messaggio, "Risultato Firma", MessageBoxButtons.OK,
                    fileErrori > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                listBox1.Items.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore durante la firma dei file:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GeneraNomeFileOutput(string fileInput, bool sovrascrivi)
        {
            string directory = Path.GetDirectoryName(fileInput) ?? "";
            string nomeFile = Path.GetFileNameWithoutExtension(fileInput);
            string estensione = Path.GetExtension(fileInput).ToLower();

            // Caso speciale: file già .p7m (firma multipla)
            if (estensione == ".p7m")
            {
                // Conta le firme esistenti nel nome del file
                int numeroFirme = ContaFirmeNelNome(nomeFile) + 1;
                
                // Rimuovi eventuali numeratori esistenti dal nome
                string nomeBase = RimuoviNumeratoreDalNome(nomeFile);
                
                if (sovrascrivi)
                {
                    // Sostituisci con nuovo numeratore
                    string nuovoNome = $"{nomeBase}({numeroFirme}).p7m";
                    string percorsoOutput = Path.Combine(directory, nuovoNome);
                    
                    // Se esiste già, aggiungi X
                    if (File.Exists(percorsoOutput) && percorsoOutput != fileInput)
                    {
                        nuovoNome = $"{nomeBase}({numeroFirme}X).p7m";
                        percorsoOutput = Path.Combine(directory, nuovoNome);
                        
                        // Continua ad aggiungere X finché non trovi un nome libero
                        int contatoreX = 1;
                        while (File.Exists(percorsoOutput))
                        {
                            nuovoNome = $"{nomeBase}({numeroFirme}{new string('X', contatoreX)}).p7m";
                            percorsoOutput = Path.Combine(directory, nuovoNome);
                            contatoreX++;
                        }
                    }
                    
                    return percorsoOutput;
                }
                else
                {
                    // Modalità copia con suffisso _firmato
                    string nuovoNome = $"{nomeBase}({numeroFirme})_firmato.p7m";
                    string percorsoOutput = Path.Combine(directory, nuovoNome);
                    
                    if (File.Exists(percorsoOutput))
                    {
                        nuovoNome = $"{nomeBase}({numeroFirme}X)_firmato.p7m";
                        percorsoOutput = Path.Combine(directory, nuovoNome);
                        
                        int contatoreX = 1;
                        while (File.Exists(percorsoOutput))
                        {
                            nuovoNome = $"{nomeBase}({numeroFirme}{new string('X', contatoreX)})_firmato.p7m";
                            percorsoOutput = Path.Combine(directory, nuovoNome);
                            contatoreX++;
                        }
                    }
                    
                    return percorsoOutput;
                }
            }

            // File normali (prima firma)
            // Aggiungi (1) per indicare la prima firma
            string nomeConFirma;
            
            if (estensione == ".pdf")
            {
                nomeConFirma = $"{nomeFile}(1).p7m";
            }
            else
            {
                nomeConFirma = $"{nomeFile}(1){estensione}.p7m";
            }
            
            string percorsoFinale = Path.Combine(directory, nomeConFirma);
            
            // Gestisci conflitti con X
            if (File.Exists(percorsoFinale))
            {
                if (estensione == ".pdf")
                {
                    nomeConFirma = $"{nomeFile}(1X).p7m";
                }
                else
                {
                    nomeConFirma = $"{nomeFile}(1X){estensione}.p7m";
                }
                
                percorsoFinale = Path.Combine(directory, nomeConFirma);
                
                int contatoreX = 1;
                while (File.Exists(percorsoFinale))
                {
                    if (estensione == ".pdf")
                    {
                        nomeConFirma = $"{nomeFile}(1{new string('X', contatoreX)}).p7m";
                    }
                    else
                    {
                        nomeConFirma = $"{nomeFile}(1{new string('X', contatoreX)}){estensione}.p7m";
                    }
                    
                    percorsoFinale = Path.Combine(directory, nomeConFirma);
                    contatoreX++;
                }
            }
            
            return percorsoFinale;
        }

        private int ContaFirmeNelNome(string nomeFile)
        {
            // Cerca pattern (N) o (NX...) alla fine del nome
            var match = System.Text.RegularExpressions.Regex.Match(nomeFile, @"\((\d+)X*\)$");
            if (match.Success && int.TryParse(match.Groups[1].Value, out int numero))
            {
                return numero;
            }
            return 0;
        }

        private string RimuoviNumeratoreDalNome(string nomeFile)
        {
            // Rimuovi pattern (N) o (NX...) alla fine del nome
            return System.Text.RegularExpressions.Regex.Replace(nomeFile, @"\(\d+X*\)$", "").TrimEnd();
        }

        private X509Certificate2? CaricaCertificatoDaThumbprint(string thumbprint)
        {
            using (var store = new X509Store(StoreName.My, StoreLocation.CurrentUser))
            {
                store.Open(OpenFlags.ReadOnly);
                var certs = store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, false);
                if (certs.Count > 0)
                {
                    return certs[0];
                }
            }
            return null;
        }

        private void FirmaFileCAdES(string fileInput, string fileOutput, X509Certificate2 certificate)
        {
            byte[] fileData = File.ReadAllBytes(fileInput);

            if (certificate == null)
            {
                throw new Exception("Nessun certificato disponibile per la firma.");
            }

            if (!certificate.HasPrivateKey)
            {
                throw new Exception("Il certificato selezionato non ha una chiave privata associata.");
            }

            ContentInfo contentInfo = new ContentInfo(fileData);
            SignedCms signedCms = new SignedCms(contentInfo, false);

            CmsSigner cmsSigner = new CmsSigner(certificate)
            {
                IncludeOption = X509IncludeOption.WholeChain,
                DigestAlgorithm = new Oid("2.16.840.1.101.3.4.2.1")
            };

            Pkcs9SigningTime signingTime = new Pkcs9SigningTime(DateTime.Now);
            cmsSigner.SignedAttributes.Add(signingTime);

            signedCms.ComputeSignature(cmsSigner, false);

            byte[] signedData = signedCms.Encode();
            File.WriteAllBytes(fileOutput, signedData);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int certificatiPrecedenti = comboBoxCertificati.Items.Count;
            CaricaCertificati();
            int certificatiAttuali = comboBoxCertificati.Items.Count;

            string messaggio = $"Lista certificati aggiornata.\n\nCertificati di sottoscrizione trovati: {certificatiAttuali}";
            MessageBox.Show(messaggio, "Aggiornamento Certificati", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void listBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && listBox1.SelectedItems.Count > 0)
            {
                for (int i = listBox1.SelectedItems.Count - 1; i >= 0; i--)
                {
                    listBox1.Items.Remove(listBox1.SelectedItems[i]);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Imposta lo stato iniziale
            AggiornaLayoutForm();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            AggiornaLayoutForm();
        }

        private void AggiornaLayoutForm()
        {
            // Calcola margini e spaziature
            int margineSinistro = 12;
            int margineDestro = 12;
            int spazioBottoni = 110; // Spazio per i pulsanti a destra

            // Aggiorna larghezza comboBox certificati
            if (comboBoxCertificati != null && button1 != null)
            {
                comboBoxCertificati.Width = this.ClientSize.Width - margineSinistro - margineDestro - spazioBottoni;
            }

            // Aggiorna posizione pulsante Aggiorna
            if (button1 != null)
            {
                button1.Left = this.ClientSize.Width - margineDestro - 100;
            }

            // Aggiorna posizione pulsante Aggiungi File
            if (btnFile != null)
            {
                btnFile.Left = this.ClientSize.Width - margineDestro - 100;
            }

            // Aggiorna dimensioni listBox
            if (listBox1 != null && btnFirma != null)
            {
                listBox1.Width = this.ClientSize.Width - margineSinistro - margineDestro - spazioBottoni;
                listBox1.Height = this.ClientSize.Height - listBox1.Top - 60; // 60 = spazio per pulsante firma + margine
            }

            // Aggiorna posizione pulsante Firma (in basso)
            if (btnFirma != null)
            {
                btnFirma.Top = this.ClientSize.Height - 40;
            }

            // Aggiorna larghezza pictureBox1
            if (pictureBox1 != null)
            {
                pictureBox1.Width = this.ClientSize.Width - 20;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://odpservizi.com/",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Impossibile aprire il sito web:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listBox1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void listBox1_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[]? files = e.Data.GetData(DataFormats.FileDrop) as string[];
                    
                    if (files != null)
                    {
                        int filesAdded = 0;
                        int filesDuplicate = 0;

                        foreach (string filePath in files)
                        {
                            if (File.Exists(filePath))
                            {
                                if (!listBox1.Items.Contains(filePath))
                                {
                                    listBox1.Items.Add(filePath);
                                    filesAdded++;
                                }
                                else
                                {
                                    filesDuplicate++;
                                }
                            }
                        }

                        if (filesAdded > 0)
                        {
                            string messaggio = $"{filesAdded} file aggiunti alla lista";
                            if (filesDuplicate > 0)
                            {
                                messaggio += $"\n{filesDuplicate} file duplicati ignorati";
                            }
                            MessageBox.Show(messaggio, "File Aggiunti", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (filesDuplicate > 0)
                        {
                            MessageBox.Show($"{filesDuplicate} file già presenti nella lista sono stati ignorati.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore durante l'aggiunta dei file:\n{ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
