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

        private static string Key = "65501427771183305900947904142954";
        public static void RememberUsernameAndPassword(string username, string password)
        {
                string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
                string ShortKeyPath = @"SOFTWARE\DVLD";
                string ValueName = "CredentialData";
                string DataToSave = "";

            if (username == "")
            {
                try
                {
                    using (RegistryKey baseKay = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                    {
                        using (RegistryKey key = baseKay.OpenSubKey(ShortKeyPath, true))
                        {
                            if(key != null)
                            {
                                if (key.GetValue(ValueName) != null)
                                {
                                    //Delete the specified value
                                    key.DeleteValue(ValueName, true);
                                }  

                                return;
                            
                            }
                            
                        }
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    MessageBox.Show("UnauthorizedAccessException: Run the program with administrative privileges.");
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                    return;
                }
            }

            DataToSave = clsCryptoHelper.AESEncrypt(string.Join("#//#", username.ToString(), password.ToString()),Key);
            try
            {
                Registry.SetValue(KeyPath, ValueName, DataToSave);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return;
            }
        }

        public static bool GetStoredCredential(ref string username,ref string password)
        {
            string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";
            string ValueName = "CredentialData";
            try
            {
                string Credential = Registry.GetValue(KeyPath, ValueName, null) as string;

                if (Credential == null)
                    return false;

                string DecryptedCredential = clsCryptoHelper.AESDecrypt(Credential,Key);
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
