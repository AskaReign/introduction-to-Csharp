using System;
class HelloWorld {
  static void Main() {
    // initialize variables - graded assignments 
    int currentAssignments = 5;
    
    string[] names =  { "sophia", "andrew", "emma", "logan" };
    int numberOfStudents = names.Length;
    
    int[] grades = new int[currentAssignments];
    
    decimal[] scores = new decimal[numberOfStudents];
    string[] letterScores = new string[numberOfStudents];
    
    int index = 0;
    
    foreach (string name in names) {
        decimal score = 0;
        int sum = 0;
    
        if (name == "sophia") {
            grades = [ 90, 86, 87, 98, 100 ];
            foreach (int grade in grades) {
                sum += grade;
            }
            score = (decimal)sum / currentAssignments;
        }
        else if (name == "andrew") {
            grades = [ 92, 89, 81, 96, 90 ];
            foreach (int grade in grades) {
                sum += grade;
            }
            score = (decimal)sum / currentAssignments;
        }
        else if (name == "emma") {
            grades = [ 90, 85, 87, 98, 68 ];
            foreach (int grade in grades) {
                sum += grade;
            }
            score = (decimal)sum / currentAssignments;
        }
        else {
            grades = [ 90, 95, 87, 88, 96 ];
            foreach (int grade in grades) {
                sum += grade;
            }
            score = (decimal)sum / currentAssignments;
        }
        
        string letterScore;
        if (score >= 97) letterScore = "A+";
        else if (score >= 93) letterScore = "A";
        else if (score >= 90) letterScore = "A-";
        else if (score >= 87) letterScore = "B+";
        else if (score >= 83) letterScore = "B";
        else if (score >= 80) letterScore = "B-";
        else if (score >= 77) letterScore = "C+";
        else if (score >= 73) letterScore = "C";
        else if (score >= 70) letterScore = "C-";
        else if (score >= 67) letterScore = "D+";
        else if (score >= 63) letterScore = "D";
        else if (score >= 60) letterScore = "D-";
        else letterScore = "F";
        
        scores[index] = score;
        letterScores[index] = letterScore;
        
        index++;
    }
    
    index = 0;
    Console.WriteLine("Student\t\tGrade\n");
    foreach (string name in names) {
        Console.WriteLine($"{name}:\t\t" + scores[index] + "\t" + letterScores[index]);
        index++;
    }
    
    Console.WriteLine("Press the Enter key to continue");
    Console.ReadLine();
    
  }
}
