using System.Drawing;
using System.Windows.Forms;

namespace TeamTrackerResponsi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            tbNamaDeveloper = new TextBox();
            cbProyek = new ComboBox();
            cbStatusKontrak = new ComboBox();
            tbFiturSelesai = new TextBox();
            tbJumlahBug = new TextBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvDeveloper = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDeveloper).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 23);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 13;
            label1.Text = "Nama";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 55);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 12;
            label2.Text = "Proyek";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 87);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 11;
            label3.Text = "Status";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 119);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 10;
            label4.Text = "Fitur";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 151);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 9;
            label5.Text = "Bug";
            // 
            // tbNamaDeveloper
            // 
            tbNamaDeveloper.Location = new Point(98, 20);
            tbNamaDeveloper.Name = "tbNamaDeveloper";
            tbNamaDeveloper.Size = new Size(270, 23);
            tbNamaDeveloper.TabIndex = 0;
            // 
            // cbProyek
            // 
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(98, 52);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(270, 23);
            cbProyek.TabIndex = 1;
            // 
            // cbStatusKontrak
            // 
            cbStatusKontrak.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatusKontrak.FormattingEnabled = true;
            cbStatusKontrak.Location = new Point(98, 84);
            cbStatusKontrak.Name = "cbStatusKontrak";
            cbStatusKontrak.Size = new Size(270, 23);
            cbStatusKontrak.TabIndex = 2;
            // 
            // tbFiturSelesai
            // 
            tbFiturSelesai.Location = new Point(98, 116);
            tbFiturSelesai.Name = "tbFiturSelesai";
            tbFiturSelesai.Size = new Size(120, 23);
            tbFiturSelesai.TabIndex = 3;
            // 
            // tbJumlahBug
            // 
            tbJumlahBug.Location = new Point(98, 148);
            tbJumlahBug.Name = "tbJumlahBug";
            tbJumlahBug.Size = new Size(120, 23);
            tbJumlahBug.TabIndex = 4;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(20, 188);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(105, 30);
            btnInsert.TabIndex = 5;
            btnInsert.Text = "Insert";
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(138, 188);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(105, 30);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(256, 188);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(105, 30);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvDeveloper
            // 
            dgvDeveloper.AllowUserToAddRows = false;
            dgvDeveloper.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDeveloper.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeveloper.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeveloper.Location = new Point(20, 232);
            dgvDeveloper.MultiSelect = false;
            dgvDeveloper.Name = "dgvDeveloper";
            dgvDeveloper.ReadOnly = true;
            dgvDeveloper.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeveloper.Size = new Size(720, 228);
            dgvDeveloper.TabIndex = 8;
            dgvDeveloper.CellClick += dgvDeveloper_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 480);
            Controls.Add(dgvDeveloper);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(tbJumlahBug);
            Controls.Add(label5);
            Controls.Add(tbFiturSelesai);
            Controls.Add(label4);
            Controls.Add(cbStatusKontrak);
            Controls.Add(label3);
            Controls.Add(cbProyek);
            Controls.Add(label2);
            Controls.Add(tbNamaDeveloper);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1.cs";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDeveloper).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1 = null!;
        private Label label2 = null!;
        private Label label3 = null!;
        private Label label4 = null!;
        private Label label5 = null!;
        private TextBox tbNamaDeveloper = null!;
        private ComboBox cbProyek = null!;
        private ComboBox cbStatusKontrak = null!;
        private TextBox tbFiturSelesai = null!;
        private TextBox tbJumlahBug = null!;
        private Button btnInsert = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private DataGridView dgvDeveloper = null!;
    }
}
