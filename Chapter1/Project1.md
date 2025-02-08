# Project 1 - Calculate final GPA

## Expected Output:

```
Student: Sophia Johnson

Course              Grade   Credit Hours	
English 101         4       3
Algebra 101         3       3
Biology 101         3       4
Computer Science I  3       4
Psychology 101      4       3

Final GPA:          3.35
```
## C# Code
```C#
string studentName = "Sophia Johnson";
string course1Name = "English 101";
string course2Name = "Algebra 101";
string course3Name = "Biology 101";
string course4Name = "Computer Science I";
string course5Name = "Psychology 101";

int course1Grade = 4;
int course2Grade = 3;
int course3Grade = 3;
int course4Grade = 3;
int course5Grade = 4;

int course1CreditHours = 3;
int course2CreditHours = 3;
int course3CreditHours = 4;
int course4CreditHours = 4;
int course5CreditHours = 3;

int course1GradePoints = course1CreditHours * course1Grade;
int course2GradePoints = course2CreditHours * course2Grade;
int course3GradePoints = course3CreditHours * course3Grade;
int course4GradePoints = course4CreditHours * course4Grade;
int course5GradePoints = course5CreditHours * course5Grade;

decimal finalGPA =(decimal)(course1GradePoints + course2GradePoints + course3GradePoints + course4GradePoints + course5GradePoints)
/ (course1CreditHours + course2CreditHours + course3CreditHours + course4CreditHours + course5CreditHours);

Console.WriteLine($"Student: {studentName}\n");
Console.WriteLine("Course\t\t\t\tGrade\tCredit Hours");
Console.WriteLine($"{course1Name} \t\t{course1Grade} \t\t{course1CreditHours}");
Console.WriteLine($"{course2Name} \t\t{course2Grade} \t\t{course2CreditHours}");
Console.WriteLine($"{course3Name} \t\t{course3Grade} \t\t{course3CreditHours}");
Console.WriteLine($"{course4Name} \t{course4Grade} \t\t{course4CreditHours}");
Console.WriteLine($"{course5Name} \t\t{course5Grade} \t\t{course5CreditHours}");

Console.WriteLine($"\nFinal GPA:\t\t\t{finalGPA.ToString("0.00")}");
```
