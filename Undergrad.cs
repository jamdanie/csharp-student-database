/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Change History
// Date           Developer         Description
// 02/19/26       JADANIE           Initial development of Undergrad class and YearRank enum
// 02/26/26       JADANIE           Added ToString and ToStringForOutputFile overrides for proper console output and file persistence testing
// 02/27/26       JADANIE           Added Major alias property for rubric naming consistency
//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
namespace StudentDB
{
    //   note:
    // - YearRank is restricted to fixed literal values using an enum.
    // - This enforces data integrity (Freshman–Senior only).
    // - Undergrad inherits from Student and adds undergrad-specific fields.
    // - Objects of this class are stored in List<Student> to demonstrate inheritance + polymorphism.

    // enumerated type to keep track of the undergrad year rank of the students in the school 
    public enum YearRank
    {
        Freshman = 1,
        Sophomore = 2,
        Junior = 3,
        Senior = 4
    }

    internal class Undergrad : Student
    {
        public YearRank Rank { get; set; }
        public string DegreeMajor { get; set; }

        public Undergrad(string first, string last, double gpa, string email, YearRank rank, string major)
            : base(first, last, gpa, email)
        {
            Rank = rank;
            DegreeMajor = major;
        }
        // alias property for rubric naming ("major")
        public string Major
        {
            get => DegreeMajor;
            set => DegreeMajor = value;
        }

        //   NOTE:
        // - Override ToString so undergrad-specific fields display during console testing.
        // - This helps clearly verify test results in transcript output.
        public override string ToString()
        {
            string str = base.ToString();
            str += $"Rank: {Rank}\n";
            str += $"Major: {DegreeMajor}\n";
            str += "\n"; // blank line between records
            return str;
        }

        //   NOTE:
        // - This override ensures the student type and subclass data are written to the file.
        // - Required for proper end-to-end persistence across program runs.
        //   File format:
        //   Undergrad
        //   FirstName
        //   LastName
        //   GPA
        //   Email
        //   Rank
        //   Major
        public override string ToStringForOutputFile()
        {
            string str = string.Empty;
            str += $"{GetType().Name}\n";
            str += base.ToStringForOutputFile() + "\n";
            str += $"{Rank}\n";
            str += $"{DegreeMajor}";
            return str;
        }
    }
}