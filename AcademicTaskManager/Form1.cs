using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace AcademicTaskManager
{
    public partial class Form1 : Form
    {
        // REQUIREMENT 3: Collection object to store all tasks polymorphically
        private List<AcademicTask> tasks = new List<AcademicTask>();
        private const string FILE_NAME = "academic_tasks_db.json";

        public Form1()
        {
            InitializeComponent();
            RefreshTaskList();
            UpdateLabels(); // Sets the correct text fields based on default selection
        }

        // Clears the ListBox and re-adds all tasks to refresh the UI view
        private void RefreshTaskList()
        {
            listBoxTasks.Items.Clear();
            foreach (var task in tasks)
            {
                listBoxTasks.Items.Add(task); // Calls ToString() polymorphically
            }
        }

        // UI Enhancement: Changes label text fields dynamically when user clicks radio buttons
        private void TaskType_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            if (rdoProgramming.Checked)
            {
                lblProp1.Text = "Course Name:";
                lblProp2.Text = "Coding Lang:";
            }
            else if (rdoCalculus.Checked)
            {
                lblProp1.Text = "Difficulty (1-10):";
                lblProp2.Text = "Graph? (true/false):";
            }
            else if (rdoLinear.Checked)
            {
                lblProp1.Text = "Difficulty (1-10):";
                lblProp2.Text = "Matrix Size (e.g. 3):";
            }
        }

        // REQUIREMENT 4: Create and Add Objects dynamically
        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a valid task title.", "Input Validation", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Checks which radio button is active and creates the correct object type
            if (rdoProgramming.Checked)
            {
                ProgrammingAssignment task = new ProgrammingAssignment(txtTitle.Text, dtpDueDate.Value, txtCourseOrDiff.Text, txtSpecProperty.Text);
                task.SubscribeToEvent(OnDeadlineAlert); // Attach event listener
                tasks.Add(task);
            }
            else if (rdoCalculus.Checked)
            {
                int.TryParse(txtCourseOrDiff.Text, out int diff);
                bool.TryParse(txtSpecProperty.Text, out bool reqGraph);

                CalculusTask task = new CalculusTask(txtTitle.Text, dtpDueDate.Value, diff, reqGraph);
                task.SubscribeToEvent(OnDeadlineAlert); // Attach event listener
                tasks.Add(task);
            }
            else if (rdoLinear.Checked)
            {
                int.TryParse(txtCourseOrDiff.Text, out int diff);
                int.TryParse(txtSpecProperty.Text, out int dim);

                LinearAlgebraTask task = new LinearAlgebraTask(txtTitle.Text, dtpDueDate.Value, diff, dim);
                task.SubscribeToEvent(OnDeadlineAlert); // Attach event listener
                tasks.Add(task);
            }

            RefreshTaskList();
            ClearInputs();
            MessageBox.Show("Academic task generated and added successfully.", "System Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // REQUIREMENT 4: Modify object property (Marks task as completed)
        private void btnCompleteTask_Click(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedItem is AcademicTask selectedTask)
            {
                selectedTask.IsCompleted = true; // Modify property state
                RefreshTaskList();
                MessageBox.Show($"Task '{selectedTask.Title}' status updated to Completed.", "System Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // REQUIREMENT 4: Delete object permanently from collection
        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedItem is AcademicTask selectedTask)
            {
                tasks.Remove(selectedTask); // Remove object from List
                RefreshTaskList();
                MessageBox.Show($"Task '{selectedTask.Title}' removed permanently.", "System Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // REQUIREMENT 5: Check deadlines and test event firing logic
        private void btnCheckDeadline_Click(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedItem is AcademicTask selectedTask)
            {
                string statusMessage = selectedTask.GetDeadlineStatus(); // Can trigger event
                MessageBox.Show(statusMessage, "Deadline Analysis Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // REQUIREMENT 7: Serialization (Saves data list into a JSON file)
        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(tasks, options);
                File.WriteAllText(FILE_NAME, jsonString);
                MessageBox.Show("Database state serialized and exported successfully.", "JSON Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // REQUIREMENT 7: Deserialization (Loads data list from the JSON file)
        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(FILE_NAME))
                {
                    string jsonString = File.ReadAllText(FILE_NAME);
                    tasks = JsonSerializer.Deserialize<List<AcademicTask>>(jsonString);

                    // Re-connect the event listener to all loaded tasks
                    foreach (var task in tasks)
                    {
                        task.SubscribeToEvent(OnDeadlineAlert);
                    }
                    RefreshTaskList();
                    MessageBox.Show("Database state successfully loaded from local JSON file.", "JSON Import", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Import error: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // REQUIREMENT 5: The function that runs when the event fires (Pop up alert window)
        private void OnDeadlineAlert(object sender, EventArgs e)
        {
            if (sender is AcademicTask task)
            {
                MessageBox.Show($"[CRITICAL ALERT] The deadline for task '{task.Title}' expires within 24 hours!", "Event Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Clear input boxes after adding a task
        private void ClearInputs()
        {
            txtTitle.Clear();
            txtCourseOrDiff.Clear();
            txtSpecProperty.Clear();
            dtpDueDate.Value = DateTime.Now;
        }
    }
}