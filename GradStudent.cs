/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Change History
// Date           Developer         Description
// 02/19/26       JADANIE           Initial development of GradStudent class
// 02/26/26       JADANIE           Added NOTES and standardized file persistence formatting
// 02/27/26       JADANIE           Added ToString and ToStringForOutputFile overrides for proper console output and file persistence testing
/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
namespace StudentDB
{
    //   NOTE:
    // GradStudent inherits from Student and adds graduate-specific fields.
    // Demonstrates inheritance and polymorphism by allowing GradStudent objects
    // to be stored in List<Student>.
    // Overrides output methods so persistence and testing are clearly verifiable.

    internal class GradStudent : Student
    {
        public decimal TuitionCredit { get; set; }
        public string FacultyAdvisor { get; set; }

        public GradStudent(string first, string last, double gpa, string email, decimal credit, string advisor)
            : base(first, last, gpa, email)
        {
            TuitionCredit = credit;
            FacultyAdvisor = advisor;
        }
        public string Advisor
        {
            get => FacultyAdvisor;
            set => FacultyAdvisor = value;
        }

        // Friendly output statement or the object data - for displaying to the user
        public override string ToString()
        {
            string str = base.ToString();
            str += $"Credit: {TuitionCredit:C}\n";
            str += $"Advisor: {FacultyAdvisor}\n";
            str += "\n"; // blank line between records
            return str;
        }
        
        // prints the raw data info to the file for persistent storing
        public override string ToStringForOutputFile()
        {
            //   NOTE:
            // The first line writes the type name ("GradStudent").
            // Base fields are written in consistent order.
            // Subclass-specific fields are appended.
            // This supports end-to-end persistence across program runs.

            // declare a string to "build" using the data from the stu obj
            string str = this.GetType().Name + "\n";
            str += base.ToStringForOutputFile() + "\n";
            str += $"{TuitionCredit:F2}\n";
            str += $"{FacultyAdvisor}";

            // now return the string
            return str;
        }
    }
}
