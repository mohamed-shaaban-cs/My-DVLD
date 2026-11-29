using DVLD.Global_Classes;
using DVLD.Licenses;
using DVLD.Licenses.Internatinoal_License;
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

namespace DVLD.Applications.RenewLicenseApplication
{
    public partial class frmRenewLocalLicenseApplication : Form
    {
        int _LicenseID = -1;
        clsApplication _Application = new clsApplication();
        clsLicense _NewLicense;
        
        public frmRenewLocalLicenseApplication()
        {
            InitializeComponent();
            _Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicense;
        }

        private void frmRenewLocalLicenseApplication_Load(object sender, EventArgs e)
        {
            lblOldLicenseID.Text = "[????]";
            lblRenewLicenseID.Text = "[????]";
            lblR_L_ApplicationID.Text = "[????]";

            lblApplciationDate.Text = DateTime.Now.ToString("yyyy-MMM-dd");
            lblIssueDate.Text = lblApplciationDate.Text;
            lblExpirationDate.Text = "[???]";
            lblApplicationFees.Text = _Application.ApplicationTypeInfo.ApplicationFees.ToString();
            lblCreatedByUserName.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrlLocalDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LicenseID = obj;

            lbllShowLicensesHistory.Enabled = (_LicenseID != -1);

            lblOldLicenseID.Text = _LicenseID.ToString();

            if (_LicenseID == -1)
                return;

            if (!ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsLicenseExpired())
            {
                MessageBox.Show($"Selected License is not yet expired, will expire on: {ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.ExpirationDate.ToString("yyyy/MM/dd")}",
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

            clsLicenseClass LicenseClass = clsLicenseClass.Find(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.LicenseClassID);
            lblLicenseFees.Text = LicenseClass.ClassFees.ToString();
            lblTotalFees.Text = (LicenseClass.ClassFees + _Application.ApplicationTypeInfo.ApplicationFees).ToString();

            lblExpirationDate.Text = DateTime.Now.AddYears(LicenseClass.DefaultValidityLength).ToString("yyyy-MMM-dd");
            tbNotes.Text = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.Notes;

            btnRenew.Enabled = true;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (DialogResult.No == MessageBox.Show("are you sure you want to Renew License ?", "Renew Licenes", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                return;

            _Application.ApplicantPersonID = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverInfo.PersonID;
            _Application.ApplicationDate = DateTime.Now;
            _Application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            _Application.LastStatusDate = DateTime.Now;
            _Application.PaidFees = _Application.ApplicationTypeInfo.ApplicationFees;
            _Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if(!_Application.Save())
            {
                    MessageBox.Show("Failed to save Application.", "Renew Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            lblR_L_ApplicationID.Text = _Application.ApplicationID.ToString();

            _NewLicense = new clsLicense();
            clsLicenseClass LicenseClass = clsLicenseClass.Find(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.LicenseClassID);

            _NewLicense.ApplicationID = _Application.ApplicationID;
            _NewLicense.DriverID = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverID;
            _NewLicense.LicenseClassID = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.LicenseClassID;
            _NewLicense.IssueDate = DateTime.Now;
            _NewLicense.ExpirationDate = DateTime.Now.AddYears(LicenseClass.DefaultValidityLength);
            _NewLicense.Notes = tbNotes.Text.Trim();
            _NewLicense.PaidFees = LicenseClass.ClassFees;
            _NewLicense.IsActive = true;
            _NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            _NewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;


            if(!_NewLicense.Save())
            {
                MessageBox.Show("Failed To Renew License.", "Renew Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblRenewLicenseID.Text = _NewLicense.LicenseID.ToString();

            MessageBox.Show($"International License Issued Successfully with ID {_NewLicense.ApplicationID}.", "Issue Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DeactivateCurrentLicense();

            ctrlLocalDriverLicenseInfoWithFilter1.FilterEnabled = false;

            btnRenew.Enabled = false;
            llblShowNewLicenseInfo.Enabled = true;
        }

        private void crtlClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbllShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseDriverHistory frm = new frmLicenseDriverHistory(_Application.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void llblShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDirverLicenseInfo frm = new frmLocalDirverLicenseInfo(_NewLicense.LicenseID);
            frm.ShowDialog();
        }
    }
}
