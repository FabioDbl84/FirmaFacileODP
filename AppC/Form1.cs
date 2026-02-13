using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;

namespace AppC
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

                    foreach (X509Certificate2 cert in store.Certificates)
                    {
                        if (cert.HasPrivateKey &&
                            cert.NotBefore <= DateTime.Now &&
                            cert.NotAfter >= DateTime.Now)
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
                                var certInfo = new CertificatoInfo
                                {
                                    Thumbprint = cert.Thumbprint,
                                    DisplayName = $"{cert.GetNameInfo(X509NameType.SimpleName, false)} - Scadenza: {cert.NotAfter:dd/MM/yyyy}"
                                };
                                certificatiDisponibili.Add(certInfo);
                                comboBoxCertificati.Items.Add(certInfo.DisplayName);
                            }
                        }
                    }
                }

                if (comboBoxCertificati.Items.Count > 0)
                {
                    comboBoxCertificati.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("Nessun certificato di sottoscrizione trovato.", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                        string fileOutput = filePath + ".p7m";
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

        }
    }
}
