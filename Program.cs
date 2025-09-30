using System;
using System.Windows.Forms;

namespace FlappyBirdGame
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FlappyBirdForm());
        }
    }
}