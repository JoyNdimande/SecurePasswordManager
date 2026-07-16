namespace SecurePasswordManager
{
    partial class lblStatus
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
            panel1Header = new Panel();
            label1Title = new Label();
            label1 = new Label();
            textSearch = new TextBox();
            buttonSearch = new Button();
            dgvCredentials = new DataGridView();
            buttonAdd = new Button();
            buttonEdit = new Button();
            buttonDelete = new Button();
            buttonView = new Button();
            buttonCpy = new Button();
            buttonExport = new Button();
            statusStrip1 = new StatusStrip();
            panel1Header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCredentials).BeginInit();
            SuspendLayout();
            // 
            // panel1Header
            // 
            panel1Header.BackColor = Color.SteelBlue;
            panel1Header.Controls.Add(label1Title);
            panel1Header.Dock = DockStyle.Top;
            panel1Header.Location = new Point(0, 0);
            panel1Header.Name = "panel1Header";
            panel1Header.Size = new Size(1082, 69);
            panel1Header.TabIndex = 0;
            // 
            // label1Title
            // 
            label1Title.AutoSize = true;
            label1Title.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1Title.ForeColor = Color.White;
            label1Title.Location = new Point(20, 9);
            label1Title.Name = "label1Title";
            label1Title.Size = new Size(385, 41);
            label1Title.TabIndex = 0;
            label1Title.Text = "Secure Password Manager\r\n";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 104);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 1;
            label1.Text = "Search:";
            // 
            // textSearch
            // 
            textSearch.Location = new Point(82, 97);
            textSearch.Name = "textSearch";
            textSearch.Size = new Size(323, 27);
            textSearch.TabIndex = 2;
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(411, 97);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(94, 29);
            buttonSearch.TabIndex = 3;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            // 
            // dgvCredentials
            // 
            dgvCredentials.AllowUserToAddRows = false;
            dgvCredentials.AllowUserToDeleteRows = false;
            dgvCredentials.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCredentials.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCredentials.Location = new Point(20, 168);
            dgvCredentials.Name = "dgvCredentials";
            dgvCredentials.ReadOnly = true;
            dgvCredentials.RowHeadersVisible = false;
            dgvCredentials.RowHeadersWidth = 51;
            dgvCredentials.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCredentials.Size = new Size(1033, 301);
            dgvCredentials.TabIndex = 4;
            // 
            // buttonAdd
            // 
            buttonAdd.FlatStyle = FlatStyle.Flat;
            buttonAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAdd.Location = new Point(32, 483);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(110, 40);
            buttonAdd.TabIndex = 5;
            buttonAdd.Text = "add";
            buttonAdd.UseVisualStyleBackColor = true;
            // 
            // buttonEdit
            // 
            buttonEdit.FlatStyle = FlatStyle.Flat;
            buttonEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEdit.Location = new Point(148, 483);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(110, 40);
            buttonEdit.TabIndex = 6;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = true;
            // 
            // buttonDelete
            // 
            buttonDelete.FlatStyle = FlatStyle.Flat;
            buttonDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDelete.Location = new Point(264, 483);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(110, 40);
            buttonDelete.TabIndex = 7;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // buttonView
            // 
            buttonView.FlatStyle = FlatStyle.Flat;
            buttonView.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonView.Location = new Point(380, 483);
            buttonView.Name = "buttonView";
            buttonView.Size = new Size(110, 40);
            buttonView.TabIndex = 8;
            buttonView.Text = "View";
            buttonView.UseVisualStyleBackColor = true;
            // 
            // buttonCpy
            // 
            buttonCpy.FlatStyle = FlatStyle.Flat;
            buttonCpy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCpy.Location = new Point(496, 483);
            buttonCpy.Name = "buttonCpy";
            buttonCpy.Size = new Size(110, 40);
            buttonCpy.TabIndex = 9;
            buttonCpy.Text = "Copy";
            buttonCpy.UseVisualStyleBackColor = true;
            // 
            // buttonExport
            // 
            buttonExport.FlatStyle = FlatStyle.Flat;
            buttonExport.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonExport.Location = new Point(612, 483);
            buttonExport.Name = "buttonExport";
            buttonExport.Size = new Size(110, 40);
            buttonExport.TabIndex = 10;
            buttonExport.Text = "Export";
            buttonExport.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Location = new Point(0, 631);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1082, 22);
            statusStrip1.TabIndex = 11;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 653);
            Controls.Add(statusStrip1);
            Controls.Add(buttonExport);
            Controls.Add(buttonCpy);
            Controls.Add(buttonView);
            Controls.Add(buttonDelete);
            Controls.Add(buttonEdit);
            Controls.Add(buttonAdd);
            Controls.Add(dgvCredentials);
            Controls.Add(label1);
            Controls.Add(buttonSearch);
            Controls.Add(panel1Header);
            Controls.Add(textSearch);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "lblStatus";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ready";
            panel1Header.ResumeLayout(false);
            panel1Header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCredentials).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1Header;
        private Label label1Title;
        private TextBox textSearch;
        private Label label1;
        private Button buttonSearch;
        private DataGridView dgvCredentials;
        private Button buttonAdd;
        private Button buttonEdit;
        private Button buttonDelete;
        private Button buttonView;
        private Button buttonCpy;
        private Button buttonExport;
        private StatusStrip statusStrip1;
    }
}
