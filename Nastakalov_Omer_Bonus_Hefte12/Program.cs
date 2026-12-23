using System;
using System.Windows.Forms;

namespace StudentImporter
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length == 2 && args[0] == "--self-test")
                return SelfTest.Run(args[1]);

            Application.Run(new Form1());
            return 0;
        }
    }
}
