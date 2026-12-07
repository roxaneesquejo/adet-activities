namespace StudentGradeEvaluator;

class Program
{   
    static string GetName(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? name = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(name))
            {
                return name;
            }

            Console.WriteLine("Error: Please enter a non-empty student name.");
        }
    }
    
    static double GetGrade(string prompt)
    {
        while (true)
        {    
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine()?.Trim(), out double grade))
            {
                if (grade >= 0 && grade <= 100)
                {
                    return grade;    
                }

                Console.WriteLine("Error: Please enter a valid grade ranging from 0-100. ");
                continue;
            }

            Console.WriteLine("Error: Please enter a valid numerical grade. ");
        }   
    }

    static string GetAcademicStanding(double finalGrade)
    {
        if (finalGrade >= 75)
            {
                if (finalGrade >= 90){
                   return "Excellent";    
                } else if (finalGrade >= 85){
                    return "Very Good";    
                } else if (finalGrade >= 80){
                    return "Good";    
                } else {
                    return "Satisfactory";    
                } 
            } else {
                return "Failed";    
            } 
    }

    static void Main(string[] args)
    {
        bool repeat = true;
        Console.WriteLine("Welcome to Student Grade Evaluator!");
        while (repeat)
        {
            Console.WriteLine("Please enter the following information:");
        

            string? fullName = GetName("- Student name: ");
            double quizGrade = GetGrade("- Quiz grade: ");
            double midtermExamGrade = GetGrade("- Midterm examination grade: ");
            double finalExamGrade = GetGrade("- Final examination grade: ");


            double finalGrade = (quizGrade * 0.30) + (midtermExamGrade * 0.30) + (finalExamGrade  * 0.40);
            string academicStanding = GetAcademicStanding(finalGrade);
            string status = finalGrade >= 75 ? "PASSED" : "FAILED";

            // Output
            Console.WriteLine("");
            Console.WriteLine($"Full Name: {fullName}");
            Console.WriteLine($"Final Grade: {finalGrade:F2}");
            Console.WriteLine($"Academic Standing: {academicStanding}");
            Console.WriteLine($"Status: {status}");
            Console.WriteLine("");
          
            // Loop the program
            while (true)
            {    
                Console.Write("Do you want to evaluate another student? (Yes/No): ");
                string? repeatPrompt = Console.ReadLine()?.Trim();
            
                if (string.Equals("No", repeatPrompt, StringComparison.OrdinalIgnoreCase)) {
                    repeat = false;
                    Console.Write("Thank you for using Student Grade Evaluator.");
                    break;
                } else if (string.Equals("Yes", repeatPrompt, StringComparison.OrdinalIgnoreCase)) {
                    break;
                } else {
                    Console.WriteLine("Error: Please enter a valid input. ");
                }
            }
        }
    }
}
