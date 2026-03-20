using System.IO;

namespace _8bits
{
    public static class LogEvents
    {
        public static void LogToFile(String Title, String LogMessages)
        {
            StreamWriter swlog;
            String Filename = "Logfile.txt"; 

            if (!File.Exists(Filename))
            {
                swlog = new StreamWriter(Filename);
            }
            else
            {
                swlog=File.AppendText(Filename);
    
            
            }
            swlog.WriteLine("Log Entry");
            swlog.WriteLine("{0} {1}", DateTime.Now.ToLongDateString(), DateTime.Now.ToLongTimeString()); 
            swlog.WriteLine("Message : {0}", LogMessages);
            swlog.Close();  
        }
    }       
}
   
       
