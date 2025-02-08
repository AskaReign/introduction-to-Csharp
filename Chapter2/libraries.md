# Get started with .NET libraries
## 📖 What is the .NET Class Library?
When you need to find a book, a public library is a good place to look. After all, libraries contain thousands and thousands of books, and they're organized into sections that help you to find what you're looking for. 
- A Real-Life Library = A C# Library
- A Real-Life Library Section = A C# Class
- Real-Life Book = A C# Method
  
- You can think of a class as a container for methods, kind of like the sections of the public library.
- Developers typically keep related methods together in a single class.
### Even data types are part of the .NET Class Library
- For example, the string class has methods for converting text to uppercase and lowercase (ToUpper and ToLower).

## :Call the methods of a .NET class
```C#
Random dice = new Random();
int roll = dice.Next(1, 7);
Console.WriteLine(roll);
```
