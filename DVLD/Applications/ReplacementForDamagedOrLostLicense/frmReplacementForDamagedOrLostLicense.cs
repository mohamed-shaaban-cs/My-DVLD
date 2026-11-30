using DVLD.Global_Classes;
using DVLD.Licenses;
using DVLD.Licenses.Local_License;
using DVLD_BusinessLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Applications.ReplacementForDamagedOrLostLicense
{
    public partial class frmReplacementForDamagedOrLostLicense : Form
    {
         clsLicense NewLicense;
        int OldLicenseID = -1;


        clsApplication.enApplicationType ApplicationType;
        public frmReplacementForDamagedOrLostLicense()
        {
            InitializeComponent();
        }

        private void frmReplacementForDamagedOrLostLicense_Load(object sender, EventArgs e)
        {
            rbDamagedLicense.Checked = true;
            lblApplciationDate.Text = DateTime.Now.ToString("yyyy/MM/dd");
            lblCreatedByUserName.Text = clsGlobal.CurrentUser.UserName;
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDamagedLicense.Checked)
            {
                ApplicationType = clsApplication.enApplicationType.ReplacementForDamagedDrivingLicense;
                lblApplicationFees.Text = clsApplicationType.Find((int)ApplicationType).ApplicationFees.ToString();
            }
        }

        private void rblostLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (rblostLicense.Checked)
            { 
                ApplicationType = clsApplication.enApplicationType.ReplacementForALostDrivingLicense;
                lblApplicationFees.Text = clsApplicationType.Find((int)ApplicationType).ApplicationFees.ToString();
            }
        }

        private void ctrlLocalDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            OldLicenseID = obj;

            lblOldLicenseID.Text = OldLicenseID.ToString();

            lbllShowLicensesHistory.Enabled = (OldLicenseID != -1);

            if (OldLicenseID == -1)
                return;

            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsLicenseExpired())
            {
                MessageBox.Show($"Selected License is expired in: {ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.ExpirationDate.ToString("yyyy/MM/dd")}",
                                 "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsActive)
            {
                MessageBox.Show($"this License Is Not Active ", "Not Active", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsDetained)
            {
                MessageBox.Show($"this License Is Detained ", "Detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            btnIssueReplacement.Enabled = true;
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (DialogResult.No == MessageBox.Show("are you sure you want to Renew License ?", "Renew Licenes", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                return;

            NewLicense = clsLicense.Find(OldLicenseID).ReplacementLicense(ApplicationType, clsGlobal.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Failed To Replace License.", "Replacement Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblReplacedLicenseID.Text = NewLicense.LicenseID.ToString();
            lblR_L_ApplicationID.Text = NewLicense.ApplicationID.ToString();

            MessageBox.Show($"License Replaced Successfully with ID {NewLicense.ApplicationID}.", "Issue Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ctrlLocalDriverLicenseInfoWithFilter1.FilterEnabled = false;

            gbReplacementFor.Enabled = false;

            btnIssueReplacement.Enabled = false;
            llblShowNewLicenseInfo.Enabled = true;
            
        }

        private void lbllShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseDriverHistory frm = new frmLicenseDriverHistory(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llblShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDirverLicenseInfo frm = new frmLocalDirverLicenseInfo(NewLicense.LicenseID);
            frm.ShowDialog();
        }

        private void crtlClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
