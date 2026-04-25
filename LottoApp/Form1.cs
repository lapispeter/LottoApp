using System;
using System.Drawing;
using System.Windows.Forms;

namespace LottoApp
{
    public partial class Form1 : Form
    {
        CheckBox[] boxes = new CheckBox[90];

        public Form1()
        {
            InitializeComponent();
            SetupTable();
            CreateCheckBoxes();
            txtSelected.Text = "0";
            txtSelected.ReadOnly = true;

            btnSave.Click += BtnSave_Click;
        }

        private void SetupTable()
        {
            tablePanel.ColumnCount = 10;
            tablePanel.RowCount = 9;

            tablePanel.ColumnStyles.Clear();
            tablePanel.RowStyles.Clear();

            for (int i = 0; i < 10; i++)
            {
                tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
            }

            for (int i = 0; i < 9; i++)
            {
                tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 9));
            }

            tablePanel.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
            tablePanel.Dock = DockStyle.None;
        }

        private void CreateCheckBoxes()
        {
            for (int i = 0; i < 90; i++)
            {
                boxes[i] = new CheckBox();
                boxes[i].Text = (i + 1).ToString();
                boxes[i].Dock = DockStyle.Fill;
                boxes[i].TextAlign = ContentAlignment.MiddleCenter;

                boxes[i].CheckedChanged += Box_CheckedChanged;

                tablePanel.Controls.Add(boxes[i], i % 10, i / 10);
            }
        }

        private void Box_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox aktualisBox = (CheckBox)sender;

            if (aktualisBox.Checked && CountSelected() > 5)
            {
                aktualisBox.Checked = false;
                MessageBox.Show("Maximum 5 szám választható ki!", "Figyelmeztetés");
                return;
            }

            txtSelected.Text = CountSelected().ToString();
        }

        private int CountSelected()
        {
            int count = 0;

            foreach (CheckBox box in boxes)
            {
                if (box.Checked)
                {
                    count++;
                }
            }

            return count;
        }

        private string GenerateLine()
        {
            string line = "";

            foreach (CheckBox box in boxes)
            {
                if (box.Checked)
                {
                    line += box.Text + ",";
                }
            }

            if (line.EndsWith(","))
            {
                line = line.Substring(0, line.Length - 1);
            }

            return line;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (CountSelected() == 5)
            {
                string line = GenerateLine();
                Store.Write(line);

                MessageBox.Show("A mentés sikerült!", "Mentés");

                ClearSelections();
            }
            else
            {
                MessageBox.Show("Pontosan 5 számot kell kijelölni!", "Hiba");
            }
        }

        private void ClearSelections()
        {
            foreach (CheckBox box in boxes)
            {
                box.Checked = false;
            }

            txtSelected.Text = "0";
        }
    }
}