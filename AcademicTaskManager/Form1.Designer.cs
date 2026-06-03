namespace AcademicTaskManager
{
    partial class Form1
    {
        // This file holds all auto-generated layout positions for UI elements
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxTasks;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtCourseOrDiff;
        private System.Windows.Forms.TextBox txtSpecProperty;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.Button btnCompleteTask;
        private System.Windows.Forms.Button btnDeleteTask;
        private System.Windows.Forms.Button btnCheckDeadline;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblProp1;
        private System.Windows.Forms.Label lblProp2;
        private System.Windows.Forms.RadioButton rdoProgramming;
        private System.Windows.Forms.RadioButton rdoCalculus;
        private System.Windows.Forms.RadioButton rdoLinear;
        private System.Windows.Forms.GroupBox grpTaskType;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Sets up window dimensions, buttons, text fields, and click mappings upon loading
        private void InitializeComponent()
        {
            this.listBoxTasks = new System.Windows.Forms.ListBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtCourseOrDiff = new System.Windows.Forms.TextBox();
            this.txtSpecProperty = new System.Windows.Forms.TextBox();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.btnCompleteTask = new System.Windows.Forms.Button();
            this.btnDeleteTask = new System.Windows.Forms.Button();
            this.btnCheckDeadline = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblProp1 = new System.Windows.Forms.Label();
            this.lblProp2 = new System.Windows.Forms.Label();
            this.rdoProgramming = new System.Windows.Forms.RadioButton();
            this.rdoCalculus = new System.Windows.Forms.RadioButton();
            this.rdoLinear = new System.Windows.Forms.RadioButton();
            this.grpTaskType = new System.Windows.Forms.GroupBox();
            this.grpTaskType.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBoxTasks
            // 
            this.listBoxTasks.FormattingEnabled = true;
            this.listBoxTasks.Location = new System.Drawing.Point(12, 12);
            this.listBoxTasks.Name = "listBoxTasks";
            this.listBoxTasks.Size = new System.Drawing.Size(560, 199);
            this.listBoxTasks.TabIndex = 0;
            // 
            // grpTaskType
            // 
            this.grpTaskType.Controls.Add(this.rdoProgramming);
            this.grpTaskType.Controls.Add(this.rdoCalculus);
            this.grpTaskType.Controls.Add(this.rdoLinear);
            this.grpTaskType.Location = new System.Drawing.Point(12, 220);
            this.grpTaskType.Name = "grpTaskType";
            this.grpTaskType.Size = new System.Drawing.Size(560, 45);
            this.grpTaskType.TabIndex = 1;
            this.grpTaskType.TabStop = false;
            this.grpTaskType.Text = "Select Task Category";
            // 
            // rdoProgramming
            // 
            this.rdoProgramming.AutoSize = true;
            this.rdoProgramming.Checked = true;
            this.rdoProgramming.Location = new System.Drawing.Point(15, 19);
            this.rdoProgramming.Name = "rdoProgramming";
            this.rdoProgramming.Size = new System.Drawing.Size(139, 17);
            this.rdoProgramming.TabIndex = 0;
            this.rdoProgramming.TabStop = true;
            this.rdoProgramming.Text = "Programming Assignment";
            this.rdoProgramming.UseVisualStyleBackColor = true;
            this.rdoProgramming.CheckedChanged += new System.EventHandler(this.TaskType_CheckedChanged);
            // 
            // rdoCalculus
            // 
            this.rdoCalculus.AutoSize = true;
            this.rdoCalculus.Location = new System.Drawing.Point(200, 19);
            this.rdoCalculus.Name = "rdoCalculus";
            this.rdoCalculus.Size = new System.Drawing.Size(92, 17);
            this.rdoCalculus.TabIndex = 1;
            this.rdoCalculus.Text = "Calculus Task";
            this.rdoCalculus.UseVisualStyleBackColor = true;
            this.rdoCalculus.CheckedChanged += new System.EventHandler(this.TaskType_CheckedChanged);
            // 
            // rdoLinear
            // 
            this.rdoLinear.AutoSize = true;
            this.rdoLinear.Location = new System.Drawing.Point(350, 19);
            this.rdoLinear.Name = "rdoLinear";
            this.rdoLinear.Size = new System.Drawing.Size(121, 17);
            this.rdoLinear.TabIndex = 2;
            this.rdoLinear.Text = "Linear Algebra Task";
            this.rdoLinear.UseVisualStyleBackColor = true;
            this.rdoLinear.CheckedChanged += new System.EventHandler(this.TaskType_CheckedChanged);
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(130, 275);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(160, 20);
            this.txtTitle.TabIndex = 2;
            // 
            // txtCourseOrDiff
            // 
            this.txtCourseOrDiff.Location = new System.Drawing.Point(130, 301);
            this.txtCourseOrDiff.Name = "txtCourseOrDiff";
            this.txtCourseOrDiff.Size = new System.Drawing.Size(160, 20);
            this.txtCourseOrDiff.TabIndex = 3;
            // 
            // txtSpecProperty
            // 
            this.txtSpecProperty.Location = new System.Drawing.Point(130, 327);
            this.txtSpecProperty.Name = "txtSpecProperty";
            this.txtSpecProperty.Size = new System.Drawing.Size(160, 20);
            this.txtSpecProperty.TabIndex = 4;
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.Location = new System.Drawing.Point(130, 353);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(160, 20);
            this.dtpDueDate.TabIndex = 5;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(15, 278);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(58, 13);
            this.lblTitle.TabIndex = 12;
            this.lblTitle.Text = "Task Title:";
            // 
            // lblProp1
            // 
            this.lblProp1.AutoSize = true;
            this.lblProp1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblProp1.Location = new System.Drawing.Point(15, 304);
            this.lblProp1.Name = "lblProp1";
            this.lblProp1.Size = new System.Drawing.Size(86, 13);
            this.lblProp1.TabIndex = 13;
            this.lblProp1.Text = "Course Name:";
            // 
            // lblProp2
            // 
            this.lblProp2.AutoSize = true;
            this.lblProp2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblProp2.Location = new System.Drawing.Point(15, 330);
            this.lblProp2.Name = "lblProp2";
            this.lblProp2.Size = new System.Drawing.Size(111, 13);
            this.lblProp2.TabIndex = 14;
            this.lblProp2.Text = "Coding Language:";
            // 
            // btnAddTask
            // 
            this.btnAddTask.BackColor = System.Drawing.Color.LightCyan;
            this.btnAddTask.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnAddTask.Location = new System.Drawing.Point(310, 273);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.Size = new System.Drawing.Size(120, 46);
            this.btnAddTask.TabIndex = 6;
            this.btnAddTask.Text = "Create Task";
            this.btnAddTask.UseVisualStyleBackColor = false;
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // btnCompleteTask
            // 
            this.btnCompleteTask.Location = new System.Drawing.Point(445, 273);
            this.btnCompleteTask.Name = "btnCompleteTask";
            this.btnCompleteTask.Size = new System.Drawing.Size(125, 23);
            this.btnCompleteTask.TabIndex = 7;
            this.btnCompleteTask.Text = "Mark Completed";
            this.btnCompleteTask.UseVisualStyleBackColor = true;
            this.btnCompleteTask.Click += new System.EventHandler(this.btnCompleteTask_Click);
            // 
            // btnDeleteTask
            // 
            this.btnDeleteTask.Location = new System.Drawing.Point(445, 296);
            this.btnDeleteTask.Name = "btnDeleteTask";
            this.btnDeleteTask.Size = new System.Drawing.Size(125, 23);
            this.btnDeleteTask.TabIndex = 8;
            this.btnDeleteTask.Text = "Delete Permanent";
            this.btnDeleteTask.UseVisualStyleBackColor = true;
            this.btnDeleteTask.Click += new System.EventHandler(this.btnDeleteTask_Click);
            // 
            // btnCheckDeadline
            // 
            this.btnCheckDeadline.Location = new System.Drawing.Point(310, 325);
            this.btnCheckDeadline.Name = "btnCheckDeadline";
            this.btnCheckDeadline.Size = new System.Drawing.Size(120, 23);
            this.btnCheckDeadline.TabIndex = 9;
            this.btnCheckDeadline.Text = "Check Deadline";
            this.btnCheckDeadline.UseVisualStyleBackColor = true;
            this.btnCheckDeadline.Click += new System.EventHandler(this.btnCheckDeadline_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(445, 325);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(60, 23);
            this.btnExport.TabIndex = 10;
            this.btnExport.Text = "Save";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnImport
            // 
            this.btnImport.Location = new System.Drawing.Point(510, 325);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(60, 23);
            this.btnImport.TabIndex = 11;
            this.btnImport.Text = "Load";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 390);
            this.Controls.Add(this.lblProp2);
            this.Controls.Add(this.lblProp1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnCheckDeadline);
            this.Controls.Add(this.btnDeleteTask);
            this.Controls.Add(this.btnCompleteTask);
            this.Controls.Add(this.btnAddTask);
            this.Controls.Add(this.dtpDueDate);
            this.Controls.Add(this.txtSpecProperty);
            this.Controls.Add(this.txtCourseOrDiff);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.grpTaskType);
            this.Controls.Add(this.listBoxTasks);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Academic Task Management System (OOP Project)";
            this.grpTaskType.ResumeLayout(false);
            this.grpTaskType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}