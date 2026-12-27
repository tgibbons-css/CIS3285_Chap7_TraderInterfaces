using System;
using Unit8_SRP_F24.Contracts;

namespace Unit8_SRP_F24;

public class ConsoleLogger : ILogger
{
    public void LogMessage(string message, params object[] args)
    {
        if (message.StartsWith("WARN: "))
        {
            LogMessage("WARN", message.Substring(6), args);
        }
        else if (message.StartsWith("ERROR: "))
        {
            LogMessage("ERROR", message.Substring(7), args);
        }
        else if (message.StartsWith("INFO: "))
        {
            LogMessage("INFO", message.Substring(6), args);
        }
        else
        {
            LogMessage("INFO", message, args);
        }
    }

    private void LogMessage(string type, string message, params object[] args)
    {
        Console.WriteLine(type+": "+message, args);
        using (StreamWriter logfile = File.AppendText("log.xml"))
        {
            logfile.WriteLine("<log><type>"+type+"</type><message>" + message + "</message></log> ", args);
        }
    }
}