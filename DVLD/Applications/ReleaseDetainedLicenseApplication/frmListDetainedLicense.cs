using DVLD.Applications.ReleaseDetainedLicenseApplication;
using DVLD.Licenses;
using DVLD.Licenses.Internatinoal_License;
using DVLD.Licenses.Local_License;
using DVLD.People;
using DVLD_BusinessLogic;
using ModrenUI_Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace DVLD.DetainedLicenses
{
    public partial class frmListDetainedLicense : Form
    {
        DataTable dtAllDetainedLicenses;
        public frmListDetainedLicense()
        {
            InitializeComponent();
            cbFilters.SelectedIndex = 0;
        }

        void _RefreachList()
        {
            dtAllDetainedLicenses = clsDetainedLicense.GetAllDetainedLicenses();
            dgvList.DataSource = dtAllDetainedLicenses;
            lblRecordsCount.Text = dgvList.Rows.Count.ToString();
        }
        private void frmListDetainedLicense_Load(object sender, EventArgs e)
        {
            dtAllDetainedLicenses = clsDetainedLicense.GetAllDetainedLicenses();
            dgvList.DataSource = dtAllDetainedLicenses;
            lblRecordsCount.Text = dgvList.Rows.Count.ToString();

            DataGridViewInterfacescs.DataGridViewModernStayle(dgvList);

            if (dgvList.Rows.Count > 0)
            {
                dgvList.Columns["DetainedLicenseID"].HeaderText = "D.ID";
                dgvList.Columns["LicenseID"].HeaderText = "L.ID";
                dgvList.Columns["DetainDate"].HeaderText = "D.Date";
                dgvList.Columns["IsReleased"].HeaderText = "Is Released";
                dgvList.Columns["FineFees"].HeaderText = "Fine Fees";
                dgvList.Columns["ReleasedDate"].HeaderText = "Release Date";
                dgvList.Columns["NationalNo"].HeaderText = "N.No.";
                dgvList.Columns["FullName"].HeaderText = "Full Name";
                dgvList.Columns["ReleasedApplicationID"].HeaderText = "Release App.ID";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
            _RefreachList();
        }

        private void crtlNewLocalLicenseAppication_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
            _RefreachList();
        }

        private void crtlClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            //chack if the data table is null or has no rows
            if (dtAllDetainedLicenses == null || dtAllDetainedLicenses.Rows.Count == 0)
                return;

            switch (cbIsActive.SelectedItem.ToString())
            {
                case "Yes":
                    dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = '{1}'", "IsReleased", true);
                    break;
                case "No":
                    dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = '{1}'", "IsReleased", false);
                    break;
                default:
                    dtAllDetainedLicenses.DefaultView.RowFilter = "";
                    break;
            }

            lblRecordsCount.Text = dgvList.Rows.Count.ToString();
        }

        private void tbSeach_TextChanged(object sender, EventArgs e)
        {
            string filterColumn = "";
            switch (cbFilters.SelectedItem.ToString())
            {
                case "Detain ID":
                    filterColumn = "DetainedLicenseID";
                    break;
                case "License ID":
                    filterColumn = "LicenseID";
                    break;
                case "National No.":
                    filterColumn = "NationalNo";
                    break;
                case "Full Name":
                    filterColumn = "FullName";
                    break;
                case "Release Application ID":
                    filterColumn = "ReleasedApplicationID";
                    break;
                default:
                    filterColumn = "None";
                    break;
            }
            if (tbSearch.Text.Trim() == "" || filterColumn == "None")
            {
                dtAllDetainedLicenses.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvList.Rows.Count.ToString();
                return;
            }
            else if (filterColumn == "LicenseID" || filterColumn == "DetainedLicenseID" || filterColumn == "ReleasedApplicationID")
                dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", filterColumn, tbSearch.Text.Trim());
            else
                dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] LIKE '%{1}%'", filterColumn, tbSearch.Text.Trim());


            lblRecordsCount.Text = dgvList.Rows.Count.ToString();
        }

        private void tbSeach_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilters.SelectedItem.ToString() == "LicenseID" || cbFilters.SelectedItem.ToString() == "DetainedLicenseID" || cbFilters.SelectedItem.ToString() == "ReleasedApplicationID")
                e.Handled = (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar));
        }

        private void cbFilters_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Show or hide the search box and IsActive combo box based on the selected filter
            tbSearch.Visible = (cbFilters.SelectedItem.ToString() != "None" && cbFilters.SelectedItem.ToString() != "Is Released");
            cbIsActive.Visible = (cbFilters.SelectedItem.ToString() == "Is Released");

            // Reset the search box and IsActive combo box when the filter changes
            cbIsActive.SelectedIndex = 0;
            tbSearch.Text = "";

            if (tbSearch.Visible)
                tbSearch.Focus();
            else
                cbIsActive.Focus();

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if ((bool)dgvList.SelectedRows[0].Cells["IsReleased"].Value)
                ReleaseDetainedLicense.Enabled = false;
            else
                ReleaseDetainedLicense.Enabled = true;
        }

        private void ReleaseDetainedLicense_Click_1(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication((int)dgvList.SelectedRows[0].Cells["LicenseID"].Value);
            frm.ShowDialog();
            _RefreachList();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string NationalNo = dgvList.SelectedRows[0].Cells["NationalNo"].Value.ToString();
            frmPersonDetails frm = new frmPersonDetails(NationalNo);
            frm.ShowDialog();
        }

        private void ShowLicense_Click(object sender, EventArgs e)
        {
            frmLocalDirverLicenseInfo frm = new frmLocalDirverLicenseInfo((int)dgvList.SelectedRows[0].Cells["LicensesID"].Value);
            frm.ShowDialog();
        }

        private void ShowPersonLicenseHistory_Click(object sender, EventArgs e)
        {

            int PersonID = clsPerson.Find((string)dgvList.SelectedRows[0].Cells["NationalNo"].Value).PersonID;
            frmLicenseDriverHistory frm = new frmLicenseDriverHistory(PersonID);
            frm.ShowDialog();
        }
    }
}
