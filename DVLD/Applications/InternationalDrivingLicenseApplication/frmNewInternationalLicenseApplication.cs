using DVLD.Global_Classes;
using DVLD.Licenses;
using DVLD.Licenses.Internatinoal_License;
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

namespace DVLD.Applications.InternationalDrivingLicenseApplication
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        int _LocalLicenseID = -1;
        clsInternationalLicense _InternationalLicense;
        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
        }

        bool _HandleLicenseClass()
        {
            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.LicenseClassID != 3)
            {
                MessageBox.Show($"Selected license should be class 3 ", "Invalid License Class", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
                return true;
        }
        bool _HandleIsLicenseActive()
        {
            if (!ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsActive)
            {
                MessageBox.Show($"this License Is Not Active ", "Not Active", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
                return true;
        }
        bool _HandleIsLicenseDetained()
        {
            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsDetained)
            {
                MessageBox.Show($"this License Is Detained ", "Detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return false;
            }
            return true;
        }

        bool _HandleIsLicenseExpired()
        {
            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.ExpirationDate < DateTime.Now)
            {
                MessageBox.Show("This license is expired. Please renew it before proceeding.", "License Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnIssue.Enabled = false;
                return false;
            }
            return true;
        }
        private void ctrlLocalDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LocalLicenseID = obj;
  
             lbllShowLicensesHistory.Enabled = (_LocalLicenseID != -1);

            //show Local License ID in l.LicenseID lable On Screen.
            ctrlInternationalDrivingLicenseApplicationInfo1.LocalLicenseID = _LocalLicenseID;

            // if Local License Not Found.
            if (_LocalLicenseID == -1) 
                return; 



            if (!_HandleLicenseClass())
                return;

            _InternationalLicense = clsInternationalLicense.FindByDriverID(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverID);

            if(_InternationalLicense != null)
            {
                MessageBox.Show("This person was already issued an international license.", "Already Issued", MessageBoxButtons.OK, MessageBoxIcon.Error);
                llblShowLicenseInfo.Enabled = true;
                lbllShowLicensesHistory.Enabled = true;
                return;
            }
            else
            {
                btnIssue.Enabled = true;
                llblShowLicenseInfo.Enabled = false;
            }

            if (!_HandleIsLicenseActive())
                return;

            if (!_HandleIsLicenseExpired())
                return;

            if (!_HandleIsLicenseDetained())
                return;

            btnIssue.Enabled = true;
        }

        private void ctrlLocalDriverLicenseInfoWithFilter1_FindClick(object sender, EventArgs e)
        {

        }

        private void crtlClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbllShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense == null)
            {
                MessageBox.Show("Error: Select Local License First.", "Local License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmLicenseDriverHistory frm = new frmLicenseDriverHistory(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense == null)
            {
                MessageBox.Show("Error: Select Valid Local License.", "Local License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (DialogResult.No == MessageBox.Show("are you sure you want to issue License ?", "Issue Licenes", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                return;

            _InternationalLicense = new clsInternationalLicense();


            _InternationalLicense.ApplicantPersonID = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverInfo.PersonID;
            _InternationalLicense.ApplicationDate = DateTime.Now;
            _InternationalLicense.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            _InternationalLicense.LastStatusDate = DateTime.Now;
            _InternationalLicense.PaidFees = ctrlInternationalDrivingLicenseApplicationInfo1.ApplicationType.ApplicationFees;
            _InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            _InternationalLicense.DriverID = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverID;
            _InternationalLicense.IssuedUsingLocalLicenseID = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.LicenseID;
            _InternationalLicense.IssueDate = DateTime.Now;
            _InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            


            if (!_InternationalLicense.Save())
            {
                MessageBox.Show("Failed to issue the International License.", "Issue Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ctrlInternationalDrivingLicenseApplicationInfo1.ApplicationID = _InternationalLicense.ApplicationID;
            ctrlInternationalDrivingLicenseApplicationInfo1.InternationalLicenseID = _InternationalLicense.InternationalLicenseID;

            MessageBox.Show($"International License Issued Successfully with ID {_InternationalLicense.ApplicationID}.", "Issue Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            

            ctrlLocalDriverLicenseInfoWithFilter1.FilterEnabled = false;

            btnIssue.Enabled = false;
            llblShowLicenseInfo.Enabled = true;
            lbllShowLicensesHistory.Enabled = true;
        }

        private void llblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense == null)
            {
                MessageBox.Show("Error: Select Local License First.", "Local License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmInternationalDriverLicenseInfo frm = new frmInternationalDriverLicenseInfo(_InternationalLicense.InternationalLicenseID);
            frm.ShowDialog();
        }

    }
}
