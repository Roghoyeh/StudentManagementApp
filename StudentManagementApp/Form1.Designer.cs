namespace StudentManagementApp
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
            lblName = new Label();
            lblAge = new Label();
            lblMajor = new Label();
            lblId = new Label();
            txtName = new TextBox();
            txtAge = new TextBox();
            txtMajor = new TextBox();
            txtId = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            dgvStudents = new DataGridView();
            btnClear = new Button();
            btnLoad = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(273, 79);
            lblName.MinimumSize = new Size(110, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(110, 20);
            lblName.TabIndex = 0;
            lblName.Text = ":Name";
            lblName.TextAlign = ContentAlignment.TopRight;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(273, 108);
            lblAge.MinimumSize = new Size(110, 20);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(110, 20);
            lblAge.TabIndex = 1;
            lblAge.Text = ":Age";
            lblAge.TextAlign = ContentAlignment.TopRight;
            // 
            // lblMajor
            // 
            lblMajor.AutoSize = true;
            lblMajor.Location = new Point(273, 140);
            lblMajor.MinimumSize = new Size(110, 20);
            lblMajor.Name = "lblMajor";
            lblMajor.Size = new Size(110, 20);
            lblMajor.TabIndex = 2;
            lblMajor.Text = ":Major";
            lblMajor.TextAlign = ContentAlignment.TopRight;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(273, 50);
            lblId.MinimumSize = new Size(110, 20);
            lblId.Name = "lblId";
            lblId.Size = new Size(110, 20);
            lblId.TabIndex = 3;
            lblId.Text = ":StudentId";
            lblId.TextAlign = ContentAlignment.TopRight;
            // 
            // txtName
            // 
            txtName.Location = new Point(167, 76);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 4;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(167, 105);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(100, 23);
            txtAge.TabIndex = 5;
            // 
            // txtMajor
            // 
            txtMajor.Location = new Point(167, 137);
            txtMajor.Name = "txtMajor";
            txtMajor.Size = new Size(100, 23);
            txtMajor.TabIndex = 6;
            // 
            // txtId
            // 
            txtId.Location = new Point(167, 50);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(354, 212);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(192, 212);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 23);
            btnEdit.TabIndex = 9;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(273, 212);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(354, 253);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(-1, 299);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.Size = new Size(240, 150);
            dgvStudents.TabIndex = 12;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(192, 253);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(273, 253);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 14;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(445, 460);
            Controls.Add(btnLoad);
            Controls.Add(btnClear);
            Controls.Add(dgvStudents);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(txtId);
            Controls.Add(txtMajor);
            Controls.Add(txtAge);
            Controls.Add(txtName);
            Controls.Add(lblId);
            Controls.Add(lblMajor);
            Controls.Add(lblAge);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student  Manager System";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblAge;
        private Label lblMajor;
        private Label lblId;
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtMajor;
        private TextBox txtId;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnSearch;
        private DataGridView dgvStudents;
        private Button btnClear;
        private Button btnLoad;
    }
}
