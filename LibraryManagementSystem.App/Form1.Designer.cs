namespace LibraryManagementSystem.App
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            txtSearch = new TextBox();
            dgvBooks = new DataGridView();
            grpCheckout = new GroupBox();
            btnProcessCheckout = new Button();
            lblCheckoutStatus = new Label();
            txtCheckoutTitle = new TextBox();
            lblCheckoutTitle = new Label();
            txtCheckoutId = new TextBox();
            lblCheckoutId = new Label();
            txtCheckoutQty = new TextBox();
            lblCheckoutQty = new Label();
            dgvActivityLog = new DataGridView();
            lblActivityLog = new Label();
            grpCalculator = new GroupBox();
            lblFeeResult = new Label();
            btnCalculateFee = new Button();
            cmbMemberType = new ComboBox();
            numDaysLate = new NumericUpDown();
            lblDaysLate = new Label();
            grpAddBook = new GroupBox();
            btnAddBook = new Button();
            txtAddAuthor = new TextBox();
            lblAddAuthor = new Label();
            txtAddQuantity = new TextBox();
            lblAddQuantity = new Label();
            txtAddYear = new TextBox();
            lblAddYear = new Label();
            txtAddIsbn = new TextBox();
            lblAddIsbn = new Label();
            txtAddTitle = new TextBox();
            lblAddTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            grpCheckout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivityLog).BeginInit();
            grpCalculator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysLate).BeginInit();
            grpAddBook.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.ForeColor = Color.Black;
            txtSearch.Location = new Point(14, 20);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by title or ISBN...";
            txtSearch.Size = new Size(571, 27);
            txtSearch.TabIndex = 0;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(24, 119, 242);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(24, 119, 242);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(231, 243, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvBooks.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.GridColor = Color.FromArgb(228, 230, 235);
            dgvBooks.Location = new Point(14, 64);
            dgvBooks.Margin = new Padding(3, 4, 3, 4);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(787, 400);
            dgvBooks.TabIndex = 1;
            // 
            // grpCheckout
            // 
            grpCheckout.BackColor = Color.White;
            grpCheckout.Controls.Add(btnProcessCheckout);
            grpCheckout.Controls.Add(lblCheckoutStatus);
            grpCheckout.Controls.Add(txtCheckoutTitle);
            grpCheckout.Controls.Add(lblCheckoutTitle);
            grpCheckout.Controls.Add(txtCheckoutId);
            grpCheckout.Controls.Add(lblCheckoutId);
            grpCheckout.Controls.Add(txtCheckoutQty);
            grpCheckout.Controls.Add(lblCheckoutQty);
            grpCheckout.Controls.Add(dgvActivityLog);
            grpCheckout.Controls.Add(lblActivityLog);
            grpCheckout.ForeColor = Color.Black;
            grpCheckout.Location = new Point(14, 472);
            grpCheckout.Margin = new Padding(3, 4, 3, 4);
            grpCheckout.Name = "grpCheckout";
            grpCheckout.Padding = new Padding(3, 4, 3, 4);
            grpCheckout.Size = new Size(787, 473);
            grpCheckout.TabIndex = 2;
            grpCheckout.TabStop = false;
            grpCheckout.Text = "BOOK CHECKOUT";
            // 
            // btnProcessCheckout
            // 
            btnProcessCheckout.BackColor = Color.FromArgb(24, 119, 242);
            btnProcessCheckout.FlatStyle = FlatStyle.Flat;
            btnProcessCheckout.ForeColor = Color.White;
            btnProcessCheckout.Location = new Point(229, 33);
            btnProcessCheckout.Margin = new Padding(3, 4, 3, 4);
            btnProcessCheckout.Name = "btnProcessCheckout";
            btnProcessCheckout.Size = new Size(137, 40);
            btnProcessCheckout.TabIndex = 8;
            btnProcessCheckout.Text = "Process Checkout";
            btnProcessCheckout.UseVisualStyleBackColor = false;
            // 
            // lblCheckoutStatus
            // 
            lblCheckoutStatus.BackColor = Color.FromArgb(240, 242, 245);
            lblCheckoutStatus.BorderStyle = BorderStyle.FixedSingle;
            lblCheckoutStatus.ForeColor = Color.Black;
            lblCheckoutStatus.Location = new Point(229, 100);
            lblCheckoutStatus.Name = "lblCheckoutStatus";
            lblCheckoutStatus.Size = new Size(137, 31);
            lblCheckoutStatus.TabIndex = 7;
            lblCheckoutStatus.Text = "Status";
            lblCheckoutStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtCheckoutTitle
            // 
            txtCheckoutTitle.BackColor = Color.FromArgb(240, 242, 245);
            txtCheckoutTitle.ForeColor = Color.Black;
            txtCheckoutTitle.Location = new Point(91, 147);
            txtCheckoutTitle.Margin = new Padding(3, 4, 3, 4);
            txtCheckoutTitle.Name = "txtCheckoutTitle";
            txtCheckoutTitle.ReadOnly = true;
            txtCheckoutTitle.Size = new Size(274, 27);
            txtCheckoutTitle.TabIndex = 6;
            // 
            // lblCheckoutTitle
            // 
            lblCheckoutTitle.AutoSize = true;
            lblCheckoutTitle.ForeColor = Color.Black;
            lblCheckoutTitle.Location = new Point(17, 151);
            lblCheckoutTitle.Name = "lblCheckoutTitle";
            lblCheckoutTitle.Size = new Size(41, 20);
            lblCheckoutTitle.TabIndex = 5;
            lblCheckoutTitle.Text = "Title:";
            // 
            // txtCheckoutId
            // 
            txtCheckoutId.BackColor = Color.FromArgb(240, 242, 245);
            txtCheckoutId.ForeColor = Color.Black;
            txtCheckoutId.Location = new Point(91, 100);
            txtCheckoutId.Margin = new Padding(3, 4, 3, 4);
            txtCheckoutId.Name = "txtCheckoutId";
            txtCheckoutId.ReadOnly = true;
            txtCheckoutId.Size = new Size(114, 27);
            txtCheckoutId.TabIndex = 4;
            // 
            // lblCheckoutId
            // 
            lblCheckoutId.AutoSize = true;
            lblCheckoutId.ForeColor = Color.Black;
            lblCheckoutId.Location = new Point(17, 104);
            lblCheckoutId.Name = "lblCheckoutId";
            lblCheckoutId.Size = new Size(27, 20);
            lblCheckoutId.TabIndex = 3;
            lblCheckoutId.Text = "ID:";
            // 
            // txtCheckoutQty
            // 
            txtCheckoutQty.BackColor = Color.FromArgb(240, 242, 245);
            txtCheckoutQty.ForeColor = Color.Black;
            txtCheckoutQty.Location = new Point(143, 33);
            txtCheckoutQty.Margin = new Padding(3, 4, 3, 4);
            txtCheckoutQty.Name = "txtCheckoutQty";
            txtCheckoutQty.ReadOnly = true;
            txtCheckoutQty.Size = new Size(62, 27);
            txtCheckoutQty.TabIndex = 2;
            // 
            // lblCheckoutQty
            // 
            lblCheckoutQty.AutoSize = true;
            lblCheckoutQty.ForeColor = Color.Black;
            lblCheckoutQty.Location = new Point(17, 37);
            lblCheckoutQty.Name = "lblCheckoutQty";
            lblCheckoutQty.Size = new Size(120, 20);
            lblCheckoutQty.TabIndex = 1;
            lblCheckoutQty.Text = "Current Quantity:";
            // 
            // dgvActivityLog
            // 
            dgvActivityLog.AllowUserToAddRows = false;
            dgvActivityLog.AllowUserToDeleteRows = false;
            dgvActivityLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvActivityLog.BackgroundColor = Color.White;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(24, 119, 242);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(24, 119, 242);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvActivityLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvActivityLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(231, 243, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvActivityLog.DefaultCellStyle = dataGridViewCellStyle4;
            dgvActivityLog.EnableHeadersVisualStyles = false;
            dgvActivityLog.GridColor = Color.FromArgb(228, 230, 235);
            dgvActivityLog.Location = new Point(17, 220);
            dgvActivityLog.Margin = new Padding(3, 4, 3, 4);
            dgvActivityLog.Name = "dgvActivityLog";
            dgvActivityLog.ReadOnly = true;
            dgvActivityLog.RowHeadersVisible = false;
            dgvActivityLog.RowHeadersWidth = 51;
            dgvActivityLog.Size = new Size(756, 240);
            dgvActivityLog.TabIndex = 0;
            // 
            // lblActivityLog
            // 
            lblActivityLog.AutoSize = true;
            lblActivityLog.ForeColor = Color.Black;
            lblActivityLog.Location = new Point(17, 193);
            lblActivityLog.Name = "lblActivityLog";
            lblActivityLog.Size = new Size(87, 20);
            lblActivityLog.TabIndex = 0;
            lblActivityLog.Text = "Activity Log";
            // 
            // grpCalculator
            // 
            grpCalculator.BackColor = Color.White;
            grpCalculator.Controls.Add(lblFeeResult);
            grpCalculator.Controls.Add(btnCalculateFee);
            grpCalculator.Controls.Add(cmbMemberType);
            grpCalculator.Controls.Add(numDaysLate);
            grpCalculator.Controls.Add(lblDaysLate);
            grpCalculator.ForeColor = Color.Black;
            grpCalculator.Location = new Point(807, 472);
            grpCalculator.Margin = new Padding(3, 4, 3, 4);
            grpCalculator.Name = "grpCalculator";
            grpCalculator.Padding = new Padding(3, 4, 3, 4);
            grpCalculator.Size = new Size(389, 473);
            grpCalculator.TabIndex = 3;
            grpCalculator.TabStop = false;
            grpCalculator.Text = "LATE FEE CALCULATOR";
            // 
            // lblFeeResult
            // 
            lblFeeResult.BackColor = Color.FromArgb(240, 242, 245);
            lblFeeResult.BorderStyle = BorderStyle.FixedSingle;
            lblFeeResult.ForeColor = Color.Black;
            lblFeeResult.Location = new Point(108, 382);
            lblFeeResult.Name = "lblFeeResult";
            lblFeeResult.Size = new Size(181, 44);
            lblFeeResult.TabIndex = 4;
            lblFeeResult.Text = "$0.00";
            lblFeeResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCalculateFee
            // 
            btnCalculateFee.BackColor = Color.FromArgb(24, 119, 242);
            btnCalculateFee.FlatStyle = FlatStyle.Flat;
            btnCalculateFee.ForeColor = Color.White;
            btnCalculateFee.Location = new Point(137, 263);
            btnCalculateFee.Margin = new Padding(3, 4, 3, 4);
            btnCalculateFee.Name = "btnCalculateFee";
            btnCalculateFee.Size = new Size(137, 47);
            btnCalculateFee.TabIndex = 3;
            btnCalculateFee.Text = "Calculate Fee";
            btnCalculateFee.UseVisualStyleBackColor = false;
            // 
            // cmbMemberType
            // 
            cmbMemberType.BackColor = Color.White;
            cmbMemberType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMemberType.ForeColor = Color.Black;
            cmbMemberType.FormattingEnabled = true;
            cmbMemberType.Items.AddRange(new object[] { "Student", "Faculty", "Guest" });
            cmbMemberType.Location = new Point(23, 190);
            cmbMemberType.Margin = new Padding(3, 4, 3, 4);
            cmbMemberType.Name = "cmbMemberType";
            cmbMemberType.Size = new Size(342, 28);
            cmbMemberType.TabIndex = 2;
            // 
            // numDaysLate
            // 
            numDaysLate.BackColor = Color.White;
            numDaysLate.ForeColor = Color.Black;
            numDaysLate.Location = new Point(274, 120);
            numDaysLate.Margin = new Padding(3, 4, 3, 4);
            numDaysLate.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            numDaysLate.Name = "numDaysLate";
            numDaysLate.Size = new Size(91, 27);
            numDaysLate.TabIndex = 1;
            // 
            // lblDaysLate
            // 
            lblDaysLate.AutoSize = true;
            lblDaysLate.ForeColor = Color.Black;
            lblDaysLate.Location = new Point(23, 122);
            lblDaysLate.Name = "lblDaysLate";
            lblDaysLate.Size = new Size(136, 20);
            lblDaysLate.TabIndex = 0;
            lblDaysLate.Text = "Days Late:               ";
            // 
            // grpAddBook
            // 
            grpAddBook.BackColor = Color.White;
            grpAddBook.Controls.Add(btnAddBook);
            grpAddBook.Controls.Add(txtAddAuthor);
            grpAddBook.Controls.Add(lblAddAuthor);
            grpAddBook.Controls.Add(txtAddQuantity);
            grpAddBook.Controls.Add(lblAddQuantity);
            grpAddBook.Controls.Add(txtAddYear);
            grpAddBook.Controls.Add(lblAddYear);
            grpAddBook.Controls.Add(txtAddIsbn);
            grpAddBook.Controls.Add(lblAddIsbn);
            grpAddBook.Controls.Add(txtAddTitle);
            grpAddBook.Controls.Add(lblAddTitle);
            grpAddBook.ForeColor = Color.Black;
            grpAddBook.Location = new Point(807, 20);
            grpAddBook.Margin = new Padding(3, 4, 3, 4);
            grpAddBook.Name = "grpAddBook";
            grpAddBook.Padding = new Padding(3, 4, 3, 4);
            grpAddBook.Size = new Size(389, 444);
            grpAddBook.TabIndex = 4;
            grpAddBook.TabStop = false;
            grpAddBook.Text = "ADD NEW BOOK";
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.FromArgb(24, 119, 242);
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.ForeColor = Color.White;
            btnAddBook.Location = new Point(118, 367);
            btnAddBook.Margin = new Padding(3, 4, 3, 4);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(160, 42);
            btnAddBook.TabIndex = 10;
            btnAddBook.Text = "+ Add Book";
            btnAddBook.UseVisualStyleBackColor = false;
            // 
            // txtAddAuthor
            // 
            txtAddAuthor.BackColor = Color.White;
            txtAddAuthor.ForeColor = Color.Black;
            txtAddAuthor.Location = new Point(118, 300);
            txtAddAuthor.Margin = new Padding(3, 4, 3, 4);
            txtAddAuthor.Name = "txtAddAuthor";
            txtAddAuthor.Size = new Size(251, 27);
            txtAddAuthor.TabIndex = 9;
            // 
            // lblAddAuthor
            // 
            lblAddAuthor.AutoSize = true;
            lblAddAuthor.ForeColor = Color.Black;
            lblAddAuthor.Location = new Point(27, 304);
            lblAddAuthor.Name = "lblAddAuthor";
            lblAddAuthor.Size = new Size(57, 20);
            lblAddAuthor.TabIndex = 8;
            lblAddAuthor.Text = "Author:";
            // 
            // txtAddQuantity
            // 
            txtAddQuantity.BackColor = Color.White;
            txtAddQuantity.ForeColor = Color.Black;
            txtAddQuantity.Location = new Point(118, 234);
            txtAddQuantity.Margin = new Padding(3, 4, 3, 4);
            txtAddQuantity.Name = "txtAddQuantity";
            txtAddQuantity.Size = new Size(251, 27);
            txtAddQuantity.TabIndex = 7;
            // 
            // lblAddQuantity
            // 
            lblAddQuantity.AutoSize = true;
            lblAddQuantity.ForeColor = Color.Black;
            lblAddQuantity.Location = new Point(27, 238);
            lblAddQuantity.Name = "lblAddQuantity";
            lblAddQuantity.Size = new Size(68, 20);
            lblAddQuantity.TabIndex = 6;
            lblAddQuantity.Text = "Quantity:";
            // 
            // txtAddYear
            // 
            txtAddYear.BackColor = Color.White;
            txtAddYear.ForeColor = Color.Black;
            txtAddYear.Location = new Point(118, 167);
            txtAddYear.Margin = new Padding(3, 4, 3, 4);
            txtAddYear.Name = "txtAddYear";
            txtAddYear.Size = new Size(251, 27);
            txtAddYear.TabIndex = 5;
            // 
            // lblAddYear
            // 
            lblAddYear.AutoSize = true;
            lblAddYear.ForeColor = Color.Black;
            lblAddYear.Location = new Point(27, 171);
            lblAddYear.Name = "lblAddYear";
            lblAddYear.Size = new Size(40, 20);
            lblAddYear.TabIndex = 4;
            lblAddYear.Text = "Year:";
            // 
            // txtAddIsbn
            // 
            txtAddIsbn.BackColor = Color.White;
            txtAddIsbn.ForeColor = Color.Black;
            txtAddIsbn.Location = new Point(118, 100);
            txtAddIsbn.Margin = new Padding(3, 4, 3, 4);
            txtAddIsbn.Name = "txtAddIsbn";
            txtAddIsbn.Size = new Size(251, 27);
            txtAddIsbn.TabIndex = 3;
            // 
            // lblAddIsbn
            // 
            lblAddIsbn.AutoSize = true;
            lblAddIsbn.ForeColor = Color.Black;
            lblAddIsbn.Location = new Point(27, 104);
            lblAddIsbn.Name = "lblAddIsbn";
            lblAddIsbn.Size = new Size(44, 20);
            lblAddIsbn.TabIndex = 2;
            lblAddIsbn.Text = "ISBN:";
            // 
            // txtAddTitle
            // 
            txtAddTitle.BackColor = Color.White;
            txtAddTitle.ForeColor = Color.Black;
            txtAddTitle.Location = new Point(118, 34);
            txtAddTitle.Margin = new Padding(3, 4, 3, 4);
            txtAddTitle.Name = "txtAddTitle";
            txtAddTitle.Size = new Size(251, 27);
            txtAddTitle.TabIndex = 1;
            // 
            // lblAddTitle
            // 
            lblAddTitle.AutoSize = true;
            lblAddTitle.ForeColor = Color.Black;
            lblAddTitle.Location = new Point(27, 38);
            lblAddTitle.Name = "lblAddTitle";
            lblAddTitle.Size = new Size(41, 20);
            lblAddTitle.TabIndex = 0;
            lblAddTitle.Text = "Title:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 119, 242);
            ClientSize = new Size(1214, 952);
            Controls.Add(grpAddBook);
            Controls.Add(grpCalculator);
            Controls.Add(grpCheckout);
            Controls.Add(dgvBooks);
            Controls.Add(txtSearch);
            Margin = new Padding(3, 4, 3, 4);
            MaximumSize = new Size(1232, 999);
            MinimumSize = new Size(1232, 999);
            Name = "Form1";
            Text = "Library Management System";
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            grpCheckout.ResumeLayout(false);
            grpCheckout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivityLog).EndInit();
            grpCalculator.ResumeLayout(false);
            grpCalculator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDaysLate).EndInit();
            grpAddBook.ResumeLayout(false);
            grpAddBook.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearch;
        private DataGridView dgvBooks;
        private GroupBox grpCheckout;
        private Label lblCheckoutQty;
        private TextBox txtCheckoutQty;
        private Label lblCheckoutId;
        private TextBox txtCheckoutId;
        private Label lblCheckoutTitle;
        private TextBox txtCheckoutTitle;
        private Label lblCheckoutStatus;
        private Button btnProcessCheckout;
        private Label lblActivityLog;
        private DataGridView dgvActivityLog;
        private DataGridViewTextBoxColumn colTimestamp;
        private DataGridViewTextBoxColumn colActivityType;
        private DataGridViewTextBoxColumn colDetails;
        private GroupBox grpCalculator;
        private Label lblDaysLate;
        private NumericUpDown numDaysLate;
        private ComboBox cmbMemberType;
        private Button btnCalculateFee;
        private Label lblFeeResult;
        private GroupBox grpAddBook;
        private Label lblAddTitle;
        private TextBox txtAddTitle;
        private Label lblAddIsbn;
        private TextBox txtAddIsbn;
        private Label lblAddYear;
        private TextBox txtAddYear;
        private Label lblAddQuantity;
        private TextBox txtAddQuantity;
        private Label lblAddAuthor;
        private TextBox txtAddAuthor;
        private Button btnAddBook;
    }
}