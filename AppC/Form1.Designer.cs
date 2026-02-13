namespace AppC
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnFile = new Button();
            openFileDialog1 = new OpenFileDialog();
            btnFirma = new Button();
            comboBoxCertificati = new ComboBox();
            button1 = new Button();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // btnFile
            // 
            btnFile.Location = new Point(361, 41);
            btnFile.Name = "btnFile";
            btnFile.Size = new Size(100, 23);
            btnFile.TabIndex = 1;
            btnFile.Text = "Aggiungi File";
            btnFile.UseVisualStyleBackColor = true;
            btnFile.Click += btnFile_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnFirma
            // 
            btnFirma.Location = new Point(12, 254);
            btnFirma.Name = "btnFirma";
            btnFirma.Size = new Size(75, 23);
            btnFirma.TabIndex = 3;
            btnFirma.Text = "Firma";
            btnFirma.UseVisualStyleBackColor = true;
            btnFirma.Click += btnFirma_Click;
            // 
            // comboBoxCertificati
            // 
            comboBoxCertificati.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCertificati.FormattingEnabled = true;
            comboBoxCertificati.Location = new Point(12, 12);
            comboBoxCertificati.Name = "comboBoxCertificati";
            comboBoxCertificati.Size = new Size(343, 23);
            comboBoxCertificati.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(361, 12);
            button1.Name = "button1";
            button1.Size = new Size(100, 23);
            button1.TabIndex = 5;
            button1.Text = "Aggiorna";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(12, 41);
            listBox1.Name = "listBox1";
            listBox1.SelectionMode = SelectionMode.MultiExtended;
            listBox1.Size = new Size(343, 199);
            listBox1.TabIndex = 6;
            listBox1.KeyDown += listBox1_KeyDown;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(474, 289);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(comboBoxCertificati);
            Controls.Add(btnFirma);
            Controls.Add(btnFile);
            Name = "Form1";
            Text = "Firma Facile ODP Servizi - Firma Digitale P7M";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnFile;
        private OpenFileDialog openFileDialog1;
        private Button btnFirma;
        private ComboBox comboBoxCertificati;
        private Button button1;
        private ListBox listBox1;
    }
}
