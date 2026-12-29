using System;
using System.Windows.Forms;

namespace Assignment_10._3
{
    public partial class Form1 : Form
    {
        private readonly CRUD crud = new CRUD();
        private string selectedVin;

        public Form1()
        {
            InitializeComponent();
            btnSubmit.Enabled = false;
            btnUpdateRecord.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshCars();
        }

        private void ClearFields()
        {
            txtVIN.Clear();
            txtMake.Clear();
            txtModel.Clear();
            txtPrice.Clear();
            txtYear.Clear();
        }

        private void RefreshCars()
        {
            try
            {
                dataGridView1.DataSource = crud.GetAll();
                dataGridView1.ClearSelection();
                selectedVin = null;
                ClearFields();
                txtVIN.ReadOnly = false;
                btnSubmit.Enabled = false;
                btnUpdateRecord.Enabled = false;
                btnDelete.Enabled = false;
            }
            catch (Exception)
            {
                ShowDatabaseError();
            }
        }

        private static void ShowDatabaseError()
        {
            MessageBox.Show("The database operation failed. Check the connection and try again.",
                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private bool TryGetCar(out Car car)
        {
            string error;
            if (CarInput.TryCreate(txtVIN.Text, txtMake.Text, txtModel.Text, txtYear.Text,
                txtPrice.Text, out car, out error)) return true;
            MessageBox.Show(error, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            dataGridView1.ClearSelection();
            selectedVin = null;
            ClearFields();
            txtVIN.ReadOnly = false;
            btnSubmit.Enabled = true;
            btnUpdateRecord.Enabled = false;
            btnDelete.Enabled = false;
            txtVIN.Focus();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Car car;
            if (!TryGetCar(out car)) return;
            try
            {
                crud.AddRecord(car);
            }
            catch (Exception)
            {
                ShowDatabaseError();
                return;
            }
            MessageBox.Show("New car added.");
            RefreshCars();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            var car = dataGridView1.SelectedRows.Count == 0 ? null : dataGridView1.SelectedRows[0].DataBoundItem as Car;
            if (car == null) return;
            selectedVin = car.VIN;
            txtVIN.Text = car.VIN.TrimEnd();
            txtMake.Text = car.Make.TrimEnd();
            txtModel.Text = car.Model.TrimEnd();
            txtYear.Text = car.Year.ToString();
            txtPrice.Text = car.Price.ToString("0.00");
            txtVIN.ReadOnly = true;
            btnSubmit.Enabled = false;
            btnUpdateRecord.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void btnUpdateRecord_Click(object sender, EventArgs e)
        {
            Car car;
            if (selectedVin == null || !TryGetCar(out car)) return;
            bool updated;
            try
            {
                updated = crud.UpdateRecord(selectedVin, car);
            }
            catch (Exception)
            {
                ShowDatabaseError();
                return;
            }
            MessageBox.Show(updated ? "Car updated." : "The car no longer exists.");
            RefreshCars();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedVin == null ||
                MessageBox.Show("Delete the selected car?", "Confirm deletion", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes) return;
            bool deleted;
            try
            {
                deleted = crud.DeleteRecord(selectedVin);
            }
            catch (Exception)
            {
                ShowDatabaseError();
                return;
            }
            MessageBox.Show(deleted ? "Car deleted." : "The car no longer exists.");
            RefreshCars();
        }
    }
}
