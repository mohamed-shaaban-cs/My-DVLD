using DVLD_BusinessLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Microsoft.Win32;

namespace DVLD.Global_Classes
{
    internal class clsGlobal
    {
        public static clsUser CurrentUser = new clsUser();

        public static bool RememberUsernameAndPassword(string username, string password)
        {
                string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
                string ValueName = "CredentialData";
                string DataToSave = "";

                if (username != "")
                    DataToSave = clsCryptoHelper.AESEncrypt(string.Join("#//#", username.ToString(), password.ToString()));

            try
            {
                Registry.SetValue(KeyPath, ValueName, DataToSave);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }

        public static bool GetStoredCredential(ref string username,ref string password)
        {
            string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            string ValueName = "CredentialData";
            try
            {
                string Credential = Registry.GetValue(KeyPath, ValueName, null) as string;

                if (Credential == "")
                    return false;

                string DecryptedCredential = clsCryptoHelper.AESDecrypt(Credential);
                string[] Result = DecryptedCredential.Split(new string[] { "#//#" }, StringSplitOptions.None);

                username = Result[0];
                password = Result[1];

                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

            
        }
    }
}
