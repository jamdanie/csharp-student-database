/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
// Change History
// Date       Developer   Description
// 02/10/26   JADANIE     Initial development of DbApp controller scaffold (menu loop + List<Student> storage)
// 02/12/26   JADANIE     Implemented DbApp controller: menu loop, List<Student> runtime storage, Create/Find operations.
// 02/12/26   JADANIE     Implemented ASCII persistence: load INPUT/OUTPUT .txt and save via polymorphic ToStringForOutputFile().
// 02/26/26   JADANIE     Implemented Update and Delete end-to-end with confirmation prompts and persistent output file updates.
// 02/27/26   JADANIE     Hardened reliability: file open guard, blank-line tolerant reader, safe YearRank parsing.
// 02/27/26   JADANIE     Implemented email primary-key normalization for consistent Find/Create/Update/Delete behavior.
// 02/27/26   JADANIE     Corrected Create duplicate-check after email validation; refined Save confirmation output for transcript clarity.
// 02/27/26   JADANIE     Documentation/comment cleanup to match rubric language (CRUD, PK, polymorphism, end-to-end persistence).
/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace StudentDB
{
    internal class DbApp
    {
        //   NOTE:
        // This class owns the runtime List<Student> and performs CRUD operations
        // persistence is handled by reading from the input .txt file on startup and writing to the output .txt file when saving
        // "End-to-end" means: List<Student> changes AND the output file reflects those changes

        // raw storage of the student objects representing students in the school
        private List<Student> students = new List<Student>();

        // Normalizes the EmailAddress primary key so Find/Create behave consistently (trim + case-insensitive)
        private string NormalizeEmail(string email)
        {
            return (email ?? string.Empty).Trim().ToLowerInvariant();
        }

        // Safe YearRank parsing for file input; prevents Enum.Parse crashes and accepts either
        // named values ("Freshman") or numeric menu values (1-4)
        private bool TryParseYearRank(string input, out YearRank rank)
        {
            rank = default;
            if (string.IsNullOrWhiteSpace(input)) return false;

            input = input.Trim();

            if (int.TryParse(input, out int n) && Enum.IsDefined(typeof(YearRank), n))
            {
                rank = (YearRank)n;
                return true;
            }

            if (Enum.TryParse(input, ignoreCase: true, out YearRank parsed) &&
                Enum.IsDefined(typeof(YearRank), parsed))
            {
                rank = parsed;
                return true;
            }

            return false;
        }
        public DbApp()
        {
            // if an output file exists, load it (proves persistence across runs)
            // otherwise load the original input file
            string fileToLoad = File.Exists(STUDENT_OUTPUTFILE)
                ? STUDENT_OUTPUTFILE
                : STUDENT_INPUTFILE;

            ReadStudentDataFromFile(fileToLoad);
        }

        // persistent storage files
        // input file contains original starter data
        // output file becomes the active database after first save
        private const string STUDENT_INPUTFILE = "__STUDENT_INPUTFILE__.txt";
        private const string STUDENT_OUTPUTFILE = "__STUDENT_OUTPUTFILE__.txt";

        //   NOTE:
        // this method builds real objects from the text file (persistence).
        // It also skips blank lines so the file can be human-readable.
        private void ReadStudentDataFromFile(string fileName)
        {
            // create the file object and point to the actual file on the disk - this is a text file with one student record per line in the same format as the output file
            StreamReader inFile;

            // File open guard: prevents program termination if the input/output file is missing or inaccessible.
            try
            {
                inFile = new StreamReader(fileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: Could not open database file '{fileName}'. Starting with empty database.");
                Console.WriteLine(ex.Message);
                return;
            }

            string studentType = string.Empty;

            // use the file object to read the data
            while (true)
            {
                studentType = ReadNextNonBlankLine(inFile);
                if (studentType == null)
                {
                    break; // end of file
                }

                string first = ReadNextNonBlankLine(inFile);
                string last = ReadNextNonBlankLine(inFile);
                string gpaLine = ReadNextNonBlankLine(inFile);
                string email = ReadNextNonBlankLine(inFile);



                if (first == null || last == null || gpaLine == null || email == null)
                {
                    break; // incomplete record at end of file
                }

                // validate email
                if (email.Trim() == string.Empty)
                {
                    // email address is required for student record - print an error message and skip to the next record
                    Console.WriteLine("ERROR: Email address is required for student record. Skipping record.");
                    continue;
                }

                // validate GPA parse
                if (!double.TryParse(gpaLine, out double gpa))
                {
                    Console.WriteLine($"ERROR: GPA value '{gpaLine}' is invalid. Skipping record.");
                    continue;
                }
                
                if (studentType.Equals("Undergrad", StringComparison.OrdinalIgnoreCase))
                {
                    string rankLine = ReadNextNonBlankLine(inFile);
                    string major = ReadNextNonBlankLine(inFile);

                    if (rankLine == null || major == null) break;

                    // Safe YearRank parsing for file input; prevents Enum.Parse crashes and accepts
                    // either names or numeric values (1-4).
                    if (!TryParseYearRank(rankLine, out YearRank rank))
                    {
                        Console.WriteLine($"ERROR: YearRank value '{rankLine}' is invalid. Skipping record.");
                        continue;
                    }

                    // now make a new undergrad student object and add it to the List<Student>
                    Student undergrad = new Undergrad(first, last, gpa, email, rank, major);
                    students.Add(undergrad);
                }
                else if (studentType.Equals("GradStudent", StringComparison.OrdinalIgnoreCase))
                {
                    string creditLine = ReadNextNonBlankLine(inFile);
                    string advisor = ReadNextNonBlankLine(inFile);

                    if (creditLine == null || advisor == null) break;

                    if (!decimal.TryParse(creditLine, out decimal credits))
                    {
                        Console.WriteLine($"ERROR: TuitionCredit value '{creditLine}' is invalid. Skipping record.");
                        continue;
                    }

                    // now make a new grad student object and add it to the add it to the List<Student>
                    // a grad student IS A KIND OF STUDENT - we can use a Student reference to hold the grad student 
                    // object because of inheritance and polymorphism
                    Student grad = new GradStudent(first, last, gpa, email, credits, advisor);
                    students.Add(grad);
                }
                else
                {
                    // the student type read from the file is not recognized - print an error message and skip to the next record
                    Console.WriteLine($"ERROR: {studentType} is not a valid student type.");
                }

            }

            //close the file reference - release the resource
            inFile.Close();
        }

        //   NOTE:
        // - Utility used by the file reader to skip blank lines and keep the file readable.
        private string ReadNextNonBlankLine(StreamReader inFile)
        {
            while (true)
            {
                string line = inFile.ReadLine();
                if (line == null) return null;
                line = line.Trim();
                if (line != string.Empty) return line;
            }
        }

        // main loop running the typical CRUD operations 
        public void GoDatabase()
        {

            while (true)
            {
                // display a main menu - ask for user selection
                DisplayMainMenu();

                // capture user selection 
                char selection = GetUserSelection();

                //use the users selection to determine which CRUD operation and
                // other db app 
                switch (selection)
                {
                    case 'C':
                    case 'c':
                        //[C] reate a new student record
                        CreateNewStudentRecord();
                        break;

                    case 'F':
                    case 'f':
                        //[F]ind a single existing student record
                        Console.WriteLine("\nYou chose to find a student record.");
                        Student found = FindStudentRecord(out string _);
                        if (found != null)
                        {
                            Console.WriteLine("\n--- RECORD FOUND ---");
                            Console.WriteLine(found);
                        }
                        break;

                    case 'U':
                    case 'u':
                        //[U]pdate an existing student record
                        UpdateStudentRecord();
                        break;

                    case 'D':
                    case 'd':
                        //[D]elete an existing student record
                        DeleteStudentRecord();
                        break;

                    case 'P':
                    case 'p':
                        //[P]rint all student records in the database
                        PrintAllRecords();
                        break;

                    case 'S':
                    case 's':
                        //[S]ave all changes and continue
                        SaveStudentDataToOutputFile();
                        break;

                    case 'H':
                    case 'h':
                        PrintHelpMenu();
                        break;

                    case 'E':
                    case 'e':
                        //[E]xit the app saving all changes
                        SaveStudentDataToOutputFile();
                        Environment.Exit(0);
                        break;

                    case 'Q':
                    case 'q':
                        //[Q]uit the app discard changes
                        Environment.Exit(0);
                        break;

                    default:
                        Console.Write($"\n\nERROR: {selection} is not a valid choice. Select again: ");
                        break;
                }
            }
        }

        // create a new student in the database
        // this can only be done if the student is currently not in the database
        // we will use the email address as the unique identifier for the students in the database - this is a common way to do it in real life -
        // we will assume that no two students have the same email address and that the email address is a required field for creating a student record
        private void CreateNewStudentRecord()
        {
            // use the utility method find to determine that the student to add
            //is NOT already in the database - if they are, print an error message and return to the main menu

            string email = string.Empty;
            Student stu = FindStudentRecord(out email);

            // validate email input (prevents blank primary key)
            while (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("ERROR: Email address is required.");
                Console.Write("ENTER the email address (Primary key) to search for: ");
                email = Console.ReadLine();
            }

            // Re-check the database after final email entry using normalized primary key comparison
            // (prevents false "not found" when the first Find was performed with blank/unclean input)
            stu = null;
            foreach (Student s in students)
            {
                if (NormalizeEmail(email) == NormalizeEmail(s.EmailAddress))
                {
                    stu = s;
                    break;
                }
            }

            if (stu == null)
            {
                // student is not in the database - we can add them
                Console.WriteLine($"\nCreating new student record for email: {email}");

                // first name validation (required field can't be left blnak)
                string firstName;
                do
                {
                    Console.Write("ENTER first name: ");
                    firstName = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(firstName))
                        Console.WriteLine("ERROR: First name cannot be blank.");

                } while (string.IsNullOrWhiteSpace(firstName));


                // last name validation (required field can't be left blank)
                string lastName;
                do
                {
                    Console.Write("ENTER last name: ");
                    lastName = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(lastName))
                        Console.WriteLine("ERROR: Last name cannot be blank.");

                } while (string.IsNullOrWhiteSpace(lastName));

                // GPA input protection (prevents FormatException)
                double gpa;
                while (true)
                {
                    Console.Write("ENTER gpa: ");
                    string gpaText = Console.ReadLine();

                    if (double.TryParse(gpaText, out gpa))
                    {
                        // optional guardrail: typical GPA range
                        if (gpa >= 0.0 && gpa <= 4.0) break;
                        Console.WriteLine("ERROR: GPA must be between 0.00 and 4.00.");
                    }
                    else
                    {
                        Console.WriteLine("ERROR: Please enter a valid numeric GPA (example: 3.25).");
                    }
                }

                char studentType;

                while (true)
                {
                    // input validation loop for student type selection
                    // enforces that only 'U' or 'G' are accepted before proceeding
                    // prevents invalid branching logic and ensures consistent object creation
                    Console.Write("[U]ndergrad or [G]rad student: ");
                    studentType = GetUserSelection();
                    Console.WriteLine();

                    if (studentType == 'U' || studentType == 'u' ||
                        studentType == 'G' || studentType == 'g')
                        break;

                    Console.WriteLine("ERROR: Please enter U for Undergrad or G for GradStudent.");
                }

                if (studentType == 'U' || studentType == 'u')
                {
                    // YearRank input protection (prevents bad enum cast)
                    YearRank rank;
                    while (true)
                    {
                        Console.WriteLine("[1]Freshman [2]Sophomore [3]Junior [4]Senior");
                        Console.Write("ENTER year rank in school: ");
                        string rankText = Console.ReadLine();

                        if (int.TryParse(rankText, out int rankInt) &&
                            Enum.IsDefined(typeof(YearRank), rankInt))
                        {
                            rank = (YearRank)rankInt;
                            break;
                        }

                        Console.WriteLine("ERROR: Enter a number between 1 and 4.");
                    }

                    Console.Write("ENTER degree major: ");
                    string major = Console.ReadLine();

                    // create the undergrad student object and add it to the list of students
                    stu = new Undergrad(firstName, lastName, gpa, email, rank, major);
                    students.Add(stu);

                    Console.WriteLine("\n--- CREATED UNDERGRAD RECORD ---");
                    Console.WriteLine(stu);
                }
                else if (studentType == 'G' || studentType == 'g')
                {
                    // Tuition credit input protection (prevents FormatException)
                    decimal credits;
                    while (true)
                    {
                        Console.Write("ENTER tuition credit amount: ");
                        string creditText = Console.ReadLine();

                        if (decimal.TryParse(creditText, out credits))
                        {
                            if (credits >= 0) break;
                            Console.WriteLine("ERROR: Tuition credit must be 0 or greater.");
                        }
                        else
                        {
                            Console.WriteLine("ERROR: Enter a valid numeric credit amount (example: 1500.00).");
                        }
                    }

                    // verifies that a name field is not blank and contains only acceptable 
                    // ensures advisor name is not blank and contains only valid characters.
                    string advisor;

                    do
                    {
                        Console.Write("ENTER advisor name: ");
                        advisor = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(advisor))
                        {
                            Console.WriteLine("ERROR: Advisor name cannot be blank.");
                            continue;
                        }

                        bool valid = advisor.All(c =>
                            char.IsLetter(c) ||
                            char.IsWhiteSpace(c) ||
                            c == '.' ||
                            c == '-');

                        if (!valid)
                        {
                            Console.WriteLine("ERROR: Advisor name may only contain letters, spaces, periods, or hyphens.");
                        }

                    } while (string.IsNullOrWhiteSpace(advisor) ||
                             !advisor.All(c => char.IsLetter(c) ||
                                               char.IsWhiteSpace(c) ||
                                               c == '.' ||
                                               c == '-'));

                    // create the grad student object and add it to the list of students
                    stu = new GradStudent(firstName, lastName, gpa, email, credits, advisor);
                    students.Add(stu);

                    Console.WriteLine("\n--- CREATED GRAD RECORD ---");
                    Console.WriteLine(stu);
                }
                
                //   NOTE:
                // End-to-end Create requires saving to the output file, not just updating the List<Student>.
                SaveStudentDataToOutputFile();
            }
            else
            {
                Console.WriteLine($"\nERROR: A student with email {email} already exists. Create cancelled.");
            }
        }

        // find operation will search the current list for the presence of a given email
        // address and return the student record if found, otherwise return null and print an error message
        private Student FindStudentRecord(out string email)
        {
            // Loop until user enters a non-blank email (prevents blank PK and noisy "NOT FOUND" output)
            do
            {
                Console.Write("\nENTER the email address (Primary key) to search for: ");
                email = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(email))
                    Console.WriteLine("ERROR: Email address is required.");
            } 
            
            while (string.IsNullOrWhiteSpace(email));

            // Search using normalized primary-key comparison (trim + case-insensitive)
            string normalizedSearchEmail = NormalizeEmail(email);

            foreach (Student stu in students)
            {
                if (normalizedSearchEmail == NormalizeEmail(stu.EmailAddress))
                {
                    Console.WriteLine($"FOUND email address: {stu.EmailAddress}\n");
                    return stu;
                }
            }

            Console.WriteLine($"{normalizedSearchEmail} NOT FOUND.");
            return null;
        }

        // updates selected fields of an existing student record.
        // requires confirmation before saving changes to persistent storage.
        // restores original values if update is cancelled.
        private void UpdateStudentRecord()
        {
            //   NOTE:
            // Update must be end-to-end: modify the object in the List<Student> AND save to file.
            // for simplicity, this update changes LastName and GPA only (works for both Undergrad and GradStudent).

            Console.WriteLine("\nYou chose to update a student record.");
            Student stu = FindStudentRecord(out string email);

            if (stu == null)
            {
                Console.WriteLine("\nUpdate cancelled - record not found.");
                return;
            }

            Console.WriteLine("\n--- BEFORE UPDATE ---");
            Console.WriteLine(stu);

            // store original values so we can revert if user cancels
            string originalLast = stu.LastName;
            double originalGpa = stu.GradePtAvg;

            Console.Write("ENTER new last name (leave blank to keep current): ");
            string newLast = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newLast))
            {
                stu.LastName = newLast.Trim();
            }

            Console.Write("ENTER new GPA (leave blank to keep current): ");
            string gpaLine = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(gpaLine))
            {
                if (double.TryParse(gpaLine, out double newGpa))
                {
                    // optional guardrail: typical GPA range
                    if (newGpa >= 0.0 && newGpa <= 4.0)
                    {
                        stu.GradePtAvg = newGpa;
                    }
                    else
                    {
                        Console.WriteLine("Invalid GPA range - keeping existing GPA.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid GPA entry - keeping existing GPA.");
                }
            }

            Console.WriteLine("\n--- AFTER UPDATE ---");
            Console.WriteLine(stu);

            Console.Write("\nCONFIRM update? (Y/N): ");
            char confirm = GetUserSelection();
            Console.WriteLine();

            if (confirm == 'Y' || confirm == 'y')
            {
                // End-to-end persistence
                SaveStudentDataToOutputFile();
                Console.WriteLine("\nUpdate saved.");
            }
            else
            {
                // revert changes if user cancels
                stu.LastName = originalLast;
                stu.GradePtAvg = originalGpa;
                Console.WriteLine("\nUpdate cancelled.");
            }
        }

        private void DeleteStudentRecord()
        {
            //   NOTE:
            // delete must be end-to-end: remove from the List<Student> AND save to file.
            // We delete by email because it is used as the primary key (unique identifier).

            Console.WriteLine("\nYou chose to delete a student record.");
            Student stu = FindStudentRecord(out string email);

            if (stu == null)
            {
                Console.WriteLine("\nDelete cancelled - record not found.");
                return;
            }

            Console.WriteLine("\n--- RECORD TO DELETE ---");
            Console.WriteLine(stu);

            Console.Write("\nCONFIRM delete? (Y/N): ");
            char confirm = GetUserSelection();
            Console.WriteLine();

            if (confirm == 'Y' || confirm == 'y')
            {
                students.Remove(stu);
                Console.WriteLine($"\nDeleted record for email: {email}");

                // End-to-end persistence
                SaveStudentDataToOutputFile();
            }
            else
            {
                Console.WriteLine("\nDelete cancelled.");
            }
        }
        // saves the current list of students to the output file, overwriting any existing data in that file
        private void SaveStudentDataToOutputFile()
        {
            try
            {
                using (StreamWriter outFile = new StreamWriter(STUDENT_OUTPUTFILE))
                {
                    foreach (Student stu in students)
                    {
                        outFile.WriteLine(stu.ToStringForOutputFile());
                        outFile.WriteLine();
                    }
                }
                // confirmation message with record count and file path for user feedback
                Console.WriteLine($"\nSaved {students.Count} record(s) to {STUDENT_OUTPUTFILE}.");
                Console.WriteLine($"Full path: {Path.GetFullPath(STUDENT_OUTPUTFILE)}");
            }

            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"\nERROR: Access denied when writing to {STUDENT_OUTPUTFILE}.");
                Console.WriteLine("Check file permissions or close any program locking the file.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"\nERROR: I/O failure while writing to {STUDENT_OUTPUTFILE}.");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nERROR: Unexpected problem while saving database.");
                Console.WriteLine(ex.Message);
            }
        }

        //friendly user interface to print
        // all the student records in the database - this is just a utility method to help with testing and verification of the data in the list of students
        private void PrintAllRecords()
        {
            foreach (Student stu in students)
            {
                Console.WriteLine(stu);
            }
        }

        // util way to grab a single char input form the user
        // without forcing them to press enter 
        private char GetUserSelection()
        {
            ConsoleKeyInfo key = Console.ReadKey();
            Console.WriteLine(); // keeps UI clean
            return key.KeyChar;
        }

        // utility method to display instructions for navigating the main menu
        private void DisplayMainMenu()
        {
            Console.Write(@"
    ************************************************
    ******** Student Database Main menu ************
    ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
    [C]reate a new student record
    [F]ind   a single existing student record
    [P]rint  all student records in the database
    [U]pdate an existing student record 
    [D]elete an existing student record 
    [S]ave   all changes and continue
    [H]elp   show menu instructions
    [E]xit   the app saving all changes
    [Q]uit   the app discard changes
    ************************************************
    User Selection: ");
        }

        // utility method to display instructions for navigating the main menu
        // explains each available option and when changes are saved
        // helps the end user understand how to operate the database system
        private void PrintHelpMenu()
        {
            Console.WriteLine(@"
    ************************************************************************************************
    HELP - Student Database Menu Guide

    [C] Create
        - Adds a new student record.
        - You will be asked for: email (required), first name, last name, GPA, and student type.
        - Undergrad requires: year rank + major
        - GradStudent requires: tuition credit + faculty advisor

    [F] Find
        - Searches for a student by email address.
        - Email is the unique identifier used to locate a record.

    [P] Print
        - Displays all student records currently loaded in memory.

    [U] Update
        - Finds a student by email, then allows you to change selected fields.
        - Changes are saved to the database file after the update.

    [D] Delete
        - Finds a student by email, then removes the record after confirmation.
        - Changes are saved to the database file after deletion.

    [S] Save
        - Writes the current student records to the output database file.

    [E] Exit (Save)
        - Saves changes, then exits the program.

    [Q] Quit (No Save)
        - Exits immediately without saving any changes.

    TIP:
        - If you want changes to remain after you close the program, use Save (S) or Exit (E).
    ************************************************************************************************
");
        }

    }
}