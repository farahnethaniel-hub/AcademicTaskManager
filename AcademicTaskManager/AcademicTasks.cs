using System;
using System.Text.Json.Serialization;

namespace AcademicTaskManager
{
    // ==========================================
    // LEVEL 1: BASE CLASS (The Grandfather)
    // ==========================================
    // These attributes help JSON serialize polymorphism correctly
    [JsonDerivedType(typeof(ProgrammingAssignment), typeDiscriminator: "Programming")]
    [JsonDerivedType(typeof(CalculusTask), typeDiscriminator: "Calculus")]
    [JsonDerivedType(typeof(LinearAlgebraTask), typeDiscriminator: "LinearAlgebra")]
    public abstract class AcademicTask
    {
        // Common properties for all tasks in the system
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }

        // REQUIREMENT 5: Event to alert when deadline is close (within 24 hours)
        public event EventHandler DeadlineApproaching;

        // Empty constructor needed for JSON loading
        public AcademicTask() { }

        // Constructor to initialize a new task
        public AcademicTask(string title, DateTime dueDate)
        {
            Title = title;
            DueDate = dueDate;
            IsCompleted = false;
        }

        // REQUIREMENT 2 & 6: Abstract method for Polymorphic display in the ListBox
        public abstract override string ToString();

        // Check time left and trigger the event if deadline is near
        public string GetDeadlineStatus()
        {
            if (IsCompleted) return "[RESOLVED] Already completed.";

            TimeSpan timeLeft = DueDate - DateTime.Now;
            if (timeLeft.TotalSeconds < 0) return "[OVERDUE] Past its deadline!";

            // If less than 24 hours left, trigger the alert event
            if (timeLeft.TotalHours <= 24)
            {
                DeadlineApproaching?.Invoke(this, EventArgs.Empty);
            }

            return $"[TIME LEFT] {timeLeft.Days}d, {timeLeft.Hours}h, {timeLeft.Minutes}m.";
        }

        // Helper method to attach an event handler
        public void SubscribeToEvent(EventHandler handler)
        {
            DeadlineApproaching += handler;
        }
    }

    // ==========================================
    // LEVEL 2: INTERMEDIATE CLASSES (The Fathers)
    // ==========================================

    // Class D1: Represents all math-related tasks
    public abstract class MathProblem : AcademicTask
    {
        public int DifficultyLevel { get; set; } // Special math property

        public MathProblem() { }
        public MathProblem(string title, DateTime dueDate, int difficulty)
            : base(title, dueDate)
        {
            DifficultyLevel = difficulty;
        }
    }

    // Class D2: Represents all computer science tasks (Added to fit the diagram perfectly)
    public abstract class ComputerScienceTask : AcademicTask
    {
        public string CourseName { get; set; } // Special computer science property

        public ComputerScienceTask() { }
        public ComputerScienceTask(string title, DateTime dueDate, string courseName)
            : base(title, dueDate)
        {
            CourseName = courseName;
        }
    }

    // ==========================================
    // LEVEL 3: LEAF CLASSES (The Children)
    // ==========================================

    // Class D11: Inherits from MathProblem
    public class CalculusTask : MathProblem
    {
        public bool RequiresGraphing { get; set; } // Unique calculus property

        public CalculusTask() { }
        public CalculusTask(string title, DateTime dueDate, int difficulty, bool requiresGraphing)
            : base(title, dueDate, difficulty)
        {
            RequiresGraphing = requiresGraphing;
        }

        // Polymorphic design: Custom string representation for Calculus
        public override string ToString()
        {
            string status = IsCompleted ? "[DONE]" : "[PENDING]";
            string graphStr = RequiresGraphing ? "(Graph)" : "(No Graph)";
            return $"{status} [Calculus] {Title} | Diff: {DifficultyLevel}/10 | {graphStr} | Due: {DueDate:dd/MM/yyyy}";
        }
    }

    // Class D12: Inherits from MathProblem
    public class LinearAlgebraTask : MathProblem
    {
        public int MatrixDimension { get; set; } // Unique algebra property

        public LinearAlgebraTask() { }
        public LinearAlgebraTask(string title, DateTime dueDate, int difficulty, int dimension)
            : base(title, dueDate, difficulty)
        {
            MatrixDimension = dimension;
        }

        // Polymorphic design: Custom string representation for Linear Algebra
        public override string ToString()
        {
            string status = IsCompleted ? "[DONE]" : "[PENDING]";
            return $"{status} [Linear Algebra] {Title} | Diff: {DifficultyLevel}/10 | Matrix: {MatrixDimension}x{MatrixDimension} | Due: {DueDate:dd/MM/yyyy}";
        }
    }

    // Class D21: Inherits from ComputerScienceTask
    public class ProgrammingAssignment : ComputerScienceTask
    {
        public string ProgrammingLanguage { get; set; } // Unique programming property

        public ProgrammingAssignment() { }
        public ProgrammingAssignment(string title, DateTime dueDate, string courseName, string language)
            : base(title, dueDate, courseName)
        {
            ProgrammingLanguage = language;
        }

        // Polymorphic design: Custom string representation for Programming
        public override string ToString()
        {
            string status = IsCompleted ? "[DONE]" : "[PENDING]";
            return $"{status} [Programming] {Title} | Course: {CourseName} | Lang: {ProgrammingLanguage} | Due: {DueDate:dd/MM/yyyy}";
        }
    }
}