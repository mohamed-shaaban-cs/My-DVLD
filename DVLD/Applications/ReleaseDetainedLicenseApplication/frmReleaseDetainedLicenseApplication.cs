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

namespace DVLD.Applications.ReleaseDetainedLicenseApplication
{
    public partial class frmReleaseDetainedLicenseApplication : Form
    {
        int _SelectedLicenseID = -1;

        public frmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();
        }
        public frmReleaseDetainedLicenseApplication(int licenseID)
        {
            InitializeComponent();
            _SelectedLicenseID = licenseID;

            ctrlLocalDriverLicenseInfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);
            ctrlLocalDriverLicenseInfoWithFilter1.FilterEnabled = false;
        }

        private void frmReleaseDetainedLicenseApplication_Load(object sender, EventArgs e)
        {
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees.ToString("0.00");
        }

        private void ctrlLocalDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int LicenseID = obj;

            lblLicenseID.Text = LicenseID.ToString();

            lbllShowLicensesHistory.Enabled = (LicenseID != -1);

            if (LicenseID == -1)
                return;

            
            if (!ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.IsDetained)
            {
                MessageBox.Show($"this License Is Not Detained ", "Not Detained", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRelease.Enabled = false;
                return;
            }
            decimal ApplicationFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees;
            lblDetainID.Text = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DetainedInfo.DetainID.ToString();
            lblDetainDate.Text = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DetainedInfo.DetainDate.ToString("dd/MM/yyyy");
            lblCreatedByUserName.Text = clsUser.FindByUserID(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DetainedInfo.CreatedByUserID).UserName;
            lblApplicationFees.Text = ApplicationFees.ToString("0.00");
            lblFineFees.Text = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DetainedInfo.FineFees.ToString("0.00");
            lblTotalFees.Text = (ApplicationFees + ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DetainedInfo.FineFees).ToString("0.00");
            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (DialogResult.No == MessageBox.Show("are you sure you want to Release License ?", "Release License", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                return;

            if (!ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID))
            {
                MessageBox.Show("Failed to release the license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            MessageBox.Show("License released successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblApplicationID.Text = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DetainedInfo.ReleaseApplicationID.ToString();

            ctrlLocalDriverLicenseInfoWithFilter1.FilterEnabled = false;
            llblShowLicenseInfo.Enabled = true;
            btnRelease.Enabled = false;



        }

        private void lbllShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseDriverHistory frm = new frmLicenseDriverHistory(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDirverLicenseInfo frm = new frmLocalDirverLicenseInfo(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicenseID);
            frm.ShowDialog();
        }

        private void crtlClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
