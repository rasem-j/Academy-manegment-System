using Academy_Manager_1.Models;
using Academy_Manager_1.Repositories;
using Academy_Manager_1.UI;

namespace Academy_Manager_1
{
    public static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());

        }
    }
}



//debugging I have realised not all files have the enum Discipline and some Have discipline as a string