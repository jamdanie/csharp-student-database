////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Change History 
// Date       Developer   Description
// 02/05/26   JADANIE     Created Student base class with core fields (FirstName, LastName, GradePtAvg, EmailAddress)
// 02/10/26   JADANIE     Implemented ToString() for clear console output during CRUD/testing
// 02/12/26   JADANIE     Implemented ToStringForOutputFile() base-field ordering for ASCII persistence compatibility.
// 02/19/26   JADANIE     Refined Student as a true base class for Undergrad/GradStudent (shared fields only)
// 02/26/26   JADANIE     Standardized output formatting to maintain stable read/write order across runs
// 02/27/26   JADANIE     Clarified documentation: base output excludes student type line (subclasses responsible for prefix)
////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace StudentDB
{
    // Student is the base record type for the database
    // Undergrad and GradStudent inherit from Student so the application can store mixed types in List<Student> (polymorphism)
    // This class provides:
    // Console formatting via ToString() for human-readable testing output
    // Base-field persistence formatting via ToStringForOutputFile() used by subclasses when saving to ASCII .txt
    internal class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double GradePtAvg { get; set; }
        
        // EmailAddress is the primary key (unique identifier) used by Find/Update/Delete operations
        public string EmailAddress { get; set; }

        // Initializes the base student fields used by all record types
        public Student(string fName, string lName, double gpa, string email)
        {
            FirstName = fName;
            LastName = lName;
            GradePtAvg = gpa;
            EmailAddress = email;
        }

        // Console-friendly formatting for test transcripts
        public override string ToString()
        {
            string str = "**** Student Record ************\n";
            str += $"First: {FirstName}\n";
            str += $" Last: {LastName}\n";
            str += $"  GPA: {GradePtAvg:F2}\n";
            str += $"Email: {EmailAddress}\n";
            return str;
        }
        /// <summary>
        /// Base class representing a Student record. Supports polymorphic storage and ASCII persistence.
        /// </summary>
        public virtual string ToStringForOutputFile()
        {
            // This output must stay in a consistent line order so the database can be saved and reloaded correctly
            // NOTE: Student does not write the record type header ("Undergrad"/"GradStudent")
            // Subclasses must prepend their type line before calling base.ToStringForOutputFile()

            // Standard file order (base fields):
            // FirstName
            // LastName
            // GradePtAvg
            // EmailAddress
            string str = string.Empty;
            str += $"{FirstName}\n";
            str += $"{LastName}\n";
            str += $"{GradePtAvg:F2}\n";
            str += $"{EmailAddress}";
            return str;
        }
    }
}