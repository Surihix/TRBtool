using System;
using System.IO;

namespace TRBtool.Support
{
    internal class SharedMethods
    {
        public static string TRBResourceInfoFileString = "RESOURCE_INFO";

        public static string TRBResourceTypeString = "RESOURCE_TYPE";

        public static string TRBResourceIDString = "RESOURCE_ID";

        public static void ErrorExit(string errorMsg)
        {
            Console.WriteLine(errorMsg);
            Console.ReadLine();
            Environment.Exit(0);
        }

        public static void IfFileExistsDel(string fileToDelete)
        {
            if (File.Exists(fileToDelete))
            {
                File.Delete(fileToDelete);
            }
        }
    }
}