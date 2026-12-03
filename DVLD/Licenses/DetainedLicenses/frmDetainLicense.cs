using DVLD.Global_Classes;
using DVLD.Licenses;
using DVLD.Licenses.Local_License;
using DVLD_BusinessLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.DetainedLicenses
{
    public partial class frmDetainLicense : Form
    {
        int _SelectedLicenseID;
        int _DetainID;

        public frmDetainLicense()
        {
            InitializeComponent();
        }
        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblCreatedByUserName.Text = clsGlobal.CurrentUser.UserName;
        }
        private void tbFineFees_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(tbFineFees.Text.Trim()))
            {
                errorProvider1.SetError(tbFineFees, "Fine Fees cannot be empty.");
                e.Cancel = true; // Cancel the event to prevent focus loss
            }

            if (!decimal.TryParse(tbFineFees.Text, out decimal fineFees))
            {
                errorProvider1.SetError(tbFineFees, "Please enter a valid number for Fine Fees.");
                e.Cancel = true; // Cancel the event to prevent focus loss
            }
        }

        private void tbFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Ignore the input if it's not a digit or control character
            }
        }

        private void ctrlLocalDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;

            lblLicense.Text = _SelectedLicenseID.ToString();

            lbllShowLicensesHistory.Enabled = (_SelectedLicenseID != -1);

            if (_SelectedLicenseID == -1)
                return;

            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsDetained)
            {
                MessageBox.Show($"this License Is Detained ", "Detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnDetain.Enabled = false;
                return;
            }
            tbFineFees.Focus();
            btnDetain.Enabled = true;
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if(!ValidateChildren())
            {
                MessageBox.Show("Please correct the errors before proceeding.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }   

            if (DialogResult.No == MessageBox.Show("are you sure you want to Detain License ?", "Detain License", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                return;


            _DetainID = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.Detain(decimal.Parse(tbFineFees.Text), clsGlobal.CurrentUser.UserID);

            if(_DetainID == -1)
            {
                MessageBox.Show("Failed to detain the license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDetainID.Text = _DetainID.ToString();
            MessageBox.Show($"License Detained Successfully with ID {_DetainID}.", "Detain License", MessageBoxButtons.OK, MessageBoxIcon.Information);

            tbFineFees.Enabled = false;
            ctrlLocalDriverLicenseInfoWithFilter1.FilterEnabled = false;
            btnDetain.Enabled = false;
            llblShowLicenseInfo.Enabled = true;

        }

        private void lbllShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseDriverHistory frm = new frmLicenseDriverHistory(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDirverLicenseInfo frm = new frmLocalDirverLicenseInfo(_SelectedLicenseID);
            frm.ShowDialog();
        }

        private void crtlClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}

