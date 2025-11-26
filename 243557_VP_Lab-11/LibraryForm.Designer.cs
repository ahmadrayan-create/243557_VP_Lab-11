namespace _243557_VP_Lab_11
{
    partial class LibraryForm
    {
        private System.ComponentModel.IContainer components = null;
        // Declare the four DataGridView controls
        private System.Windows.Forms.DataGridView dgvBooksAuthors;
        private System.Windows.Forms.DataGridView dgvBooksCategories;
        private System.Windows.Forms.DataGridView dgvAuthorCounts;
        private System.Windows.Forms.DataGridView dgvLeftJoin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvBooksAuthors = new DataGridView();
            dgvBooksCategories = new DataGridView();
            dgvAuthorCounts = new DataGridView();
            dgvLeftJoin = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            menuStrip1 = new MenuStrip();
            mainMenuToolStripMenuItem = new ToolStripMenuItem();
            smartCartAppToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvBooksAuthors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBooksCategories).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthorCounts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLeftJoin).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvBooksAuthors
            // 
            dgvBooksAuthors.BackgroundColor = Color.Cornsilk;
            dgvBooksAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooksAuthors.Location = new Point(29, 108);
            dgvBooksAuthors.Name = "dgvBooksAuthors";
            dgvBooksAuthors.ReadOnly = true;
            dgvBooksAuthors.Size = new Size(425, 160);
            dgvBooksAuthors.TabIndex = 0;
            // 
            // dgvBooksCategories
            // 
            dgvBooksCategories.BackgroundColor = Color.Cornsilk;
            dgvBooksCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooksCategories.Location = new Point(607, 108);
            dgvBooksCategories.Name = "dgvBooksCategories";
            dgvBooksCategories.ReadOnly = true;
            dgvBooksCategories.Size = new Size(424, 160);
            dgvBooksCategories.TabIndex = 1;
            dgvBooksCategories.CellContentClick += dgvBooksCategories_CellContentClick;
            // 
            // dgvAuthorCounts
            // 
            dgvAuthorCounts.BackgroundColor = Color.Cornsilk;
            dgvAuthorCounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuthorCounts.Location = new Point(30, 379);
            dgvAuthorCounts.Name = "dgvAuthorCounts";
            dgvAuthorCounts.ReadOnly = true;
            dgvAuthorCounts.Size = new Size(423, 160);
            dgvAuthorCounts.TabIndex = 2;
            // 
            // dgvLeftJoin
            // 
            dgvLeftJoin.BackgroundColor = Color.Cornsilk;
            dgvLeftJoin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLeftJoin.Location = new Point(608, 379);
            dgvLeftJoin.Name = "dgvLeftJoin";
            dgvLeftJoin.ReadOnly = true;
            dgvLeftJoin.Size = new Size(425, 160);
            dgvLeftJoin.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 71);
            label1.Name = "label1";
            label1.Size = new Size(303, 18);
            label1.TabIndex = 4;
            label1.Text = "1. List all books with their authors";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(29, 340);
            label2.Name = "label2";
            label2.Size = new Size(450, 18);
            label2.TabIndex = 5;
            label2.Text = "3. Show each author and number of books written";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(607, 71);
            label3.Name = "label3";
            label3.Size = new Size(327, 18);
            label3.TabIndex = 6;
            label3.Text = "2. List all books with their categories";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(607, 340);
            label4.Name = "label4";
            label4.Size = new Size(350, 18);
            label4.TabIndex = 7;
            label4.Text = "4. Show authors with books (Left Join)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Stencil", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(291, 26);
            label5.Name = "label5";
            label5.Size = new Size(469, 25);
            label5.TabIndex = 8;
            label5.Text = "Scenario: Library Management System";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mainMenuToolStripMenuItem, smartCartAppToolStripMenuItem, exitToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1078, 24);
            menuStrip1.TabIndex = 9;
            menuStrip1.Text = "menuStrip1";
            // 
            // mainMenuToolStripMenuItem
            // 
            mainMenuToolStripMenuItem.Name = "mainMenuToolStripMenuItem";
            mainMenuToolStripMenuItem.Size = new Size(80, 20);
            mainMenuToolStripMenuItem.Text = "Main Menu";
            mainMenuToolStripMenuItem.Click += mainMenuToolStripMenuItem_Click;
            // 
            // smartCartAppToolStripMenuItem
            // 
            smartCartAppToolStripMenuItem.Name = "smartCartAppToolStripMenuItem";
            smartCartAppToolStripMenuItem.Size = new Size(100, 20);
            smartCartAppToolStripMenuItem.Text = "Smart Cart App";
            smartCartAppToolStripMenuItem.Click += smartCartAppToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(38, 20);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // LibraryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(1078, 602);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvBooksAuthors);
            Controls.Add(dgvBooksCategories);
            Controls.Add(dgvAuthorCounts);
            Controls.Add(dgvLeftJoin);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "LibraryForm";
            Text = "Lab 11: EF Core LINQ Joins Results";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBooksAuthors).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBooksCategories).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAuthorCounts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLeftJoin).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mainMenuToolStripMenuItem;
        private ToolStripMenuItem smartCartAppToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
    }
}