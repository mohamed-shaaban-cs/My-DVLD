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

        clsLicense NewLicense;
        public frmRenewLocalLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmRenewLocalLicenseApplication_Load(object sender, EventArgs e)
        {
            ctrlLocalDriverLicenseInfoWithFilter1.txtSearchFoucs();


            lblApplciationDate.Text = DateTime.Now.ToString("yyyy-MMM-dd");
            lblIssueDate.Text = lblApplciationDate.Text;
            lblExpirationDate.Text = "[???]";
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees.ToString();
            lblCreatedByUserName.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrlLocalDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int LicenseID = obj;

            lbllShowLicensesHistory.Enabled = (LicenseID != -1);

            lblOldLicenseID.Text = LicenseID.ToString();

            if (LicenseID == -1)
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

            lblLicenseFees.Text = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.LicenseClassInfo.ClassFees.ToString();
            lblTotalFees.Text = (ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.LicenseClassInfo.ClassFees + clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees).ToString();

            lblExpirationDate.Text = DateTime.Now.AddYears(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.LicenseClassInfo.DefaultValidityLength).ToString("yyyy-MMM-dd");
            tbNotes.Text = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.Notes;

            btnRenew.Enabled = true;
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (DialogResult.No == MessageBox.Show("are you sure you want to Renew License ?", "Renew Licenes", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                return;

            NewLicense = ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.RenewLicense(tbNotes.Text,clsGlobal.CurrentUser.UserID);


            if(NewLicense == null )
            {
                MessageBox.Show("Failed To Renew License.", "Renew Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblL_R_ApplicationID.Text = NewLicense.ApplicationID.ToString();
            lblRenewLicenseID.Text = NewLicense.LicenseID.ToString();

            MessageBox.Show($"License Renewed Successfully with ID {NewLicense.ApplicationID}.", "Issue Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
            frmLicenseDriverHistory frm = new frmLicenseDriverHistory(ctrlLocalDriverLicenseInfoWithFilter1.LocalLicense.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void llblShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLocalDirverLicenseInfo frm = new frmLocalDirverLicenseInfo(NewLicense.LicenseID);
            frm.ShowDialog();
        }
    }
}
