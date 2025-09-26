using System;
using System.Windows.Forms;

namespace ControleDeEstoqueOficial
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal da aplicação.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Abrindo o formulário principal
            Application.Run(new Form1());
        }
    }
}