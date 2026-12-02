using DVLD.Applications.Applicatino_Types;
using DVLD.Applications.InternationalDrivingLicenseApplication;
using DVLD.Applications.LocalDrivingLicenseApplication;
using DVLD.Applications.ReleaseDetainedLicenseApplication;
using DVLD.Applications.RenewLicenseApplication;
using DVLD.Applications.ReplacementForDamagedOrLostLicense;
using DVLD.Applications.Test_Types;
using DVLD.DetainedLicenses;
using DVLD.Drivers;
using DVLD.Global_Classes;
using DVLD.Login;
using DVLD.Users;
using DVLD_BusinessLogic;
using ModrenUI_Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmDVLDMain : Form
    {
        private bool IsSidebarExpand = true;
        frmLogin frmLogin;

        public frmDVLDMain(frmLogin frmlogin)
        {
            InitializeComponent();
            this.frmLogin = frmlogin;
        }
        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            frmLogin.Show();
            this.Close();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            
            UIOptimizer.EnableDoubleBufferingInAllControlsInForm(this);

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if(!timer1.Enabled)
                timer1.Start();

            this.PerformLayout();
            this.Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if(Animations.ExpandCollapseSidebarWidth(ref flowLayoutPanel1, ref IsSidebarExpand))
                timer1.Stop();
        }

        private void peopleToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            People.frmManagePeople frm = new People.frmManagePeople();
            frm.ShowDialog();
        }

        private void hiToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked_1(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageUsers frm = new frmManageUsers();
            frm.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserDetails frm = new frmUserDetails(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void changePassWordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword (clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void manageApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageApplicationTypes frm = new frmManageApplicationTypes();
            frm.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestTypes frm = new frmManageTestTypes();
            frm.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicenseApplication frm = new frmNewLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationsList frm = new frmLocalDrivingLicenseApplicationsList();
            frm.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationsList frm = new frmLocalDrivingLicenseApplicationsList();
            frm.ShowDialog();
        }

        private void dirversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frm = new frmListDrivers();
            frm.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseApplicationsList frm = new frmInternationalLicenseApplicationsList();
            frm.ShowDialog();
        }

        private void renewDrivingLicenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalLicenseApplication frm = new frmRenewLocalLicenseApplication();
            frm.ShowDialog();
        }

        private void replacementForLostOrDamaggedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplacementForDamagedOrLostLicense frm = new frmReplacementForDamagedOrLostLicense();
            frm.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
        }

        private void manageDetainedLicenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicense frm = new frmListDetainedLicense();
            frm.ShowDialog();
        }
    }
}
