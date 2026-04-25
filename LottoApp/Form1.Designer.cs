namespace LottoApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSelected = new TextBox();
            btnSave = new Button();
            tablePanel = new TableLayoutPanel();
            SuspendLayout();
            // 
            // txtSelected
            // 
            txtSelected.Location = new Point(453, 55);
            txtSelected.Name = "txtSelected";
            txtSelected.Size = new Size(62, 31);
            txtSelected.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(559, 52);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 2;
            btnSave.Text = "Mentés";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // tablePanel
            // 
            tablePanel.ColumnCount = 10;
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tablePanel.Location = new Point(57, 145);
            tablePanel.Name = "tablePanel";
            tablePanel.RowCount = 9;
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tablePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tablePanel.Size = new Size(995, 427);
            tablePanel.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1116, 608);
            Controls.Add(tablePanel);
            Controls.Add(btnSave);
            Controls.Add(txtSelected);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtSelected;
        private Button btnSave;
        private TableLayoutPanel tablePanel;
    }
}
