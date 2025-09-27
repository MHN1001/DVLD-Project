using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace DVLD_Data_Access_Layer.Global
{
    internal class Util
    {
        public static void LogExeptionInTheEventLog(Exception ex)
        {
            string SourceName = ConfigurationManager.AppSettings["EventLog_SourceName"];
            string LogName = ConfigurationManager.AppSettings["EventLog_LogName"];

            try
            {
                if(EventLog.SourceExists(SourceName))
                {
                    EventLog.CreateEventSource(SourceName, LogName);
                }

                EventLog.WriteEntry(SourceName, "Error : " + ex.Message.ToString(), EventLogEntryType.Error);

            }
            catch
            {

            }


        }


    }
}
