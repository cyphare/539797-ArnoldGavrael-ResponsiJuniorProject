using System;
using System.Windows.Forms;
using TeamTrackerResponsi.Database;
using TeamTrackerResponsi.Models;
using TeamTrackerResponsi.Repositories;

namespace TeamTrackerResponsi
{
    public partial class Form1 : Form
    {
        private readonly IProyekRepository _proyekRepo = new ProyekRepository();
        private readonly IDeveloperRepository _devRepo = new DeveloperRepository();
        private int _selectedDevId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            ConfigureUiControls();

            if (!DatabaseHelper.TestConnection(out string err))
            {
                MessageBox.Show($"Gagal terhubung ke PostgreSQL:\n{err}", "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadDropdowns();
            LoadData();
        }

        private void ConfigureUiControls()
        {
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatusKontrak.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvDeveloper.ReadOnly = true;
            dgvDeveloper.AllowUserToAddRows = false;
            dgvDeveloper.MultiSelect = false;
            dgvDeveloper.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeveloper.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadDropdowns()
        {
            cbProyek.DataSource = _proyekRepo.GetAll();
            cbProyek.DisplayMember = "DisplayText";
            cbProyek.ValueMember = "Id";
            cbProyek.SelectedIndex = -1;

            cbStatusKontrak.Items.Clear();
            cbStatusKontrak.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            cbStatusKontrak.SelectedIndex = -1;
        }

        private void LoadData()
        {
            try
            {
                dgvDeveloper.DataSource = _devRepo.GetAllWithMetrics();
                if (dgvDeveloper.Columns.Contains("ID_Proyek"))
                    dgvDeveloper.Columns["ID_Proyek"]!.Visible = false;
                if (dgvDeveloper.Columns.Contains("Total Gaji"))
                    dgvDeveloper.Columns["Total Gaji"]!.DefaultCellStyle.Format = "Rp #,##0";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error memuat data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Polymorphism: 1 tipe developer, 2 implementasi
        private Developer BuatDeveloperDariInput(int id = 0)
        {
            if (cbProyek.SelectedValue == null || cbStatusKontrak.SelectedItem == null)
                throw new ArgumentException("Pilih Proyek dan Status Kontrak terlebih dahulu!");
            if (!int.TryParse(tbFiturSelesai.Text, out int fitur) || !int.TryParse(tbJumlahBug.Text, out int bug))
                throw new ArgumentException("Fitur Selesai dan Jumlah Bug harus berupa angka bulat!");

            int idProyek = Convert.ToInt32(cbProyek.SelectedValue);
            string status = cbStatusKontrak.SelectedItem.ToString()!;

            return status == "Fulltime"
                ? new DeveloperFulltime(id, tbNamaDeveloper.Text, idProyek, fitur, bug)
                : new DeveloperFreelance(id, tbNamaDeveloper.Text, idProyek, fitur, bug);
        }

        private void btnInsert_Click(object? sender, EventArgs e) => SimpanDeveloper(isUpdate: false);

        private void btnUpdate_Click(object? sender, EventArgs e) => SimpanDeveloper(isUpdate: true);

        private void SimpanDeveloper(bool isUpdate)
        {
            try
            {
                if (isUpdate && _selectedDevId <= 0)
                {
                    MessageBox.Show("Klik baris data developer di tabel terlebih dahulu!", "Peringatan",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Developer dev = BuatDeveloperDariInput(isUpdate ? _selectedDevId : 0);
                decimal gajiBaru = dev.HitungTotalGaji();
                int? excludeId = isUpdate ? dev.Id : null;

                var (budget, gajiLain, cukup) = _proyekRepo.CekBudget(dev.IdProyek, gajiBaru, excludeId);
                if (!cukup)
                {
                    decimal kurang = (gajiLain + gajiBaru) - budget;
                    MessageBox.Show(
                        $"OVER BUDGET! Transaksi dibatalkan.\n\n" +
                        $"Budget Proyek     : Rp {budget:N0}\n" +
                        $"Total Gaji Lain   : Rp {gajiLain:N0}\n" +
                        $"Gaji Developer Ini: Rp {gajiBaru:N0}\n" +
                        $"Kekurangan Budget : Rp {kurang:N0}",
                        "Validasi Budget Proyek", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool ok = isUpdate ? _devRepo.Update(dev) : _devRepo.Insert(dev);
                if (ok)
                {
                    MessageBox.Show(
                        $"Data berhasil {(isUpdate ? "diubah" : "ditambahkan")}!\n" +
                        $"Skor : {dev.HitungSkor()}\n" +
                        $"Total Gaji: Rp {gajiBaru:N0}",
                        "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Operasi database gagal.", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validasi / Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedDevId <= 0)
            {
                MessageBox.Show("Pilih baris developer yang akan dihapus terlebih dahulu!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Apakah Anda yakin ingin menghapus developer ID {_selectedDevId}?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (_devRepo.Delete(_selectedDevId))
                    {
                        MessageBox.Show("Data developer berhasil dihapus!", "Berhasil",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvDeveloper_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDeveloper.Rows[e.RowIndex];

            _selectedDevId = Convert.ToInt32(row.Cells["ID"].Value);
            tbNamaDeveloper.Text = row.Cells["Nama Developer"].Value?.ToString() ?? string.Empty;
            cbProyek.SelectedValue = Convert.ToInt32(row.Cells["ID_Proyek"].Value);
            cbStatusKontrak.SelectedItem = row.Cells["Status Kontrak"].Value?.ToString();
            tbFiturSelesai.Text = row.Cells["Fitur Selesai"].Value?.ToString() ?? string.Empty;
            tbJumlahBug.Text = row.Cells["Jumlah Bug"].Value?.ToString() ?? string.Empty;
        }

        private void ClearForm()
        {
            _selectedDevId = 0;
            tbNamaDeveloper.Clear();
            tbFiturSelesai.Clear();
            tbJumlahBug.Clear();
            cbProyek.SelectedIndex = -1;
            cbStatusKontrak.SelectedIndex = -1;
        }
    }
}
