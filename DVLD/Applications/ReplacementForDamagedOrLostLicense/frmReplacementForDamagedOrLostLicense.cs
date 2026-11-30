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
using static DVLD_BusinessLogic.clsApplication;

namespace DVLD.Applications.ReplacementForDamagedOrLostLicense
{
    public partial class frmReplacementForDamagedOrLostLicense : Form
    {
         int NewLicenseID = -1;
        Decimal DamagedLicenseFees = clsApplicationType.Find((int) clsApplication.enApplicationType.ReplacementForDamagedDrivingLicense).ApplicationFees;
        Decimal LostLicenseFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReplacementForALostDrivingLicense).ApplicationFees;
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

        int _GetApplicationTypeID()
        {
            if(rbDamagedLicense.Enabled)
                return (int)clsApplication.enApplicationType.ReplacementForDamagedDrivingLicense; 
            else
                return (int)clsApplication.enApplicationType.ReplacementForALostDrivingLicense;
        }
        clsLicense.enIssueReason _GetIssueReason()
        {
            if (rbDamagedLicense.Enabled)
                return clsLicense.enIssueReason.ReplacementForDamaged;
            else
                return clsLicense.enIssueReason.ReplacementForLost;
        }
        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDamagedLicense.Checked)
            {
                lblTitle.Text = "Replacement For Damaged License";
                this.Text = lblTitle.Text;

                lblApplicationFees.Text = DamagedLicenseFees.ToString();
            }
        }

        private void rblostLicense_CheckedChanged(object sender, EventArgs e)
        {
            if (rblostLicense.Checked)
            {
                lblTitle.Text = "Replacement For Lost License";
                this.Text = lblTitle.Text;

                lblApplicationFees.Text = LostLicenseFees.ToString();
            }
        }

        private void ctrlLocalDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int OldLicenseID = obj;

            lblOldLicenseID.Text = OldLicenseID.ToString();

            lbllShowLicensesHistory.Enabled = (OldLicenseID != -1);

            if (OldLicenseID == -1)
                return;

            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsLicenseExpired())
            {
                MessageBox.Show($"Selected License is expired in: {ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.ExpirationDate.ToString("yyyy/MM/dd")}",
                                 "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                return;
            }

            if (!ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsActive)
            {
                MessageBox.Show($"this License Is Not Active ", "Not Active", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                return;
            }

            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsDetained)
            {
                MessageBox.Show($"this License Is Detained ", "Detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                return;
            }
            btnIssueReplacement.Enabled = true;
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (DialogResult.No == MessageBox.Show("are you sure you want to Renew License ?", "Renew Licenes", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                return;

            clsLicense NewLicense = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.ReplacementLicense(_GetApplicationTypeID(),_GetIssueReason(), clsGlobal.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Failed To Replace License.", "Replacement Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            NewLicenseID = NewLicense.LicenseID;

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
            frmLocalDirverLicenseInfo frm = new frmLocalDirverLicenseInfo(NewLicenseID);
            frm.ShowDialog();
        }

        private void crtlClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
