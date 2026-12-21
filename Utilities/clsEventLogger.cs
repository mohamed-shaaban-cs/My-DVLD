using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities
{
    public class clsEventLogger
    {
        static string SourceName = "DVLD";
        static public void LogError(Exception ex)
        {
            string massage =
                $"Excption: {ex.Message}\n\n" +
                $"Type: {ex.GetType().FullName}\n\n" +
                $"Stack Trace: \n{ex.StackTrace}";


            //Create event Source if it does not Exist.
            if (!EventLog.SourceExists(SourceName))
            {
                EventLog.CreateEventSource(SourceName, "Application");
            }
            EventLog.WriteEntry(SourceName, massage, EventLogEntryType.Error);
        }
        //static public void WriteEntryWindowsEventLog(Exception ex)
        //{
        //    string massage =
        //        $"Excption: {ex.Message}\n\n" +
        //        $"Type: {ex.GetType().FullName}\n\n" +
        //        $"Stack Trace: \n{ex.StackTrace}";


        //    //Create event Source if it does not Exist.
        //    if (!EventLog.SourceExists(SourceName))
        //    {
        //        EventLog.CreateEventSource(SourceName, "Application");
        //    }
        //    EventLog.WriteEntry(SourceName, massage, EventLogEntryType.Error);
        //}
    }
}
