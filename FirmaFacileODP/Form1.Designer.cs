namespace FirmaFacileODP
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnFile = new Button();
            openFileDialog1 = new OpenFileDialog();
            btnFirma = new Button();
            comboBoxCertificati = new ComboBox();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            listBox1 = new ListBox();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnFile
            // 
            btnFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFile.Location = new Point(361, 125);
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
            btnFirma.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnFirma.Location = new Point(12, 338);
            btnFirma.Name = "btnFirma";
            btnFirma.Size = new Size(75, 23);
            btnFirma.TabIndex = 3;
            btnFirma.Text = "Firma";
            btnFirma.UseVisualStyleBackColor = true;
            btnFirma.Click += btnFirma_Click;
            // 
            // comboBoxCertificati
            // 
            comboBoxCertificati.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBoxCertificati.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCertificati.FormattingEnabled = true;
            comboBoxCertificati.Location = new Point(12, 96);
            comboBoxCertificati.Name = "comboBoxCertificati";
            comboBoxCertificati.Size = new Size(343, 23);
            comboBoxCertificati.TabIndex = 4;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.Location = new Point(361, 96);
            button1.Name = "button1";
            button1.Size = new Size(100, 23);
            button1.TabIndex = 5;
            button1.Text = "Aggiorna";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(10, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(452, 86);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            toolTip1.SetToolTip(pictureBox1, "Clicca per visitare il sito ODP Servizi");
            pictureBox1.Click += pictureBox1_Click;
            // 
            // listBox1
            // 
            listBox1.AllowDrop = true;
            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(12, 125);
            listBox1.Name = "listBox1";
            listBox1.SelectionMode = SelectionMode.MultiExtended;
            listBox1.Size = new Size(343, 199);
            listBox1.TabIndex = 6;
            listBox1.DragDrop += listBox1_DragDrop;
            listBox1.DragEnter += listBox1_DragEnter;
            listBox1.KeyDown += listBox1_KeyDown;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 125, 139);
            ClientSize = new Size(474, 370);
            Controls.Add(pictureBox1);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(comboBoxCertificati);
            Controls.Add(btnFirma);
            Controls.Add(btnFile);
            MinimumSize = new Size(490, 400);
            Name = "Form1";
            Text = "Firma Facile ODP Servizi - Firma Digitale P7M";
            Load += Form1_Load;
            Resize += Form1_Resize;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnFile;
        private OpenFileDialog openFileDialog1;
        private Button btnFirma;
        private ComboBox comboBoxCertificati;
        private Button button1;
        private PictureBox pictureBox1;
        private ListBox listBox1;
        private ToolTip toolTip1;
    }
}
