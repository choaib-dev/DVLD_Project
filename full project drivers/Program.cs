using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace full_project_drivers
{
    internal static class Program
    {
  
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]

        
        static void Main()
        {
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
