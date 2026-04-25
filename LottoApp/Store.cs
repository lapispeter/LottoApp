using System;
using System.IO;
using System.Windows.Forms;

namespace LottoApp
{
    internal class Store
    {
        public static void Write(string line)
        {
            try
            {
                File.AppendAllText("adat.txt", line + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba mentés közben: " + ex.Message, "Hiba");
            }
        }
    }
}
