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

## 🟢 Call the methods of a .NET class
In this case, the Next() method is called **with** input parameters:
```C#
Random dice = new Random();
int roll = dice.Next(1, 7);
Console.WriteLine(roll);
```
In this case, the Next() method is called **without** input parameters:
```C#
Random dice = new Random();
int roll = dice.Next();
```
- An instance of a class is called an **object**.
- In this example, **dice** in an object of the **Random** class.

## 🟢 Stateful versus stateless methods
- In software development projects, the term **state** is used to describe the **condition of the execution environment** at a specific moment in time.
### 🚀 Stateless Methods (Static Methods):
- They Don't rely on the **current state of the application** to work properly.
- They Are implemented so that they can work **without** referencing or changing any values already stored in **memory**.
- Example:
```C#
Console.WriteLine();
```

### 🧩 Stateful Methods (Instance Methods):
- They must have access to the **state of the application** to work properly.
- They are built in such a way that they rely on values stored in **memory** by previous lines of code that have already been executed. 
- They **modify the state of the application** by updating values or storing new values in **memory**.
- In the example below, .Next() is a stateful method:
```C#
Random dice = new Random();
int roll = dice.Next(1, 7);
Console.WriteLine(roll);
```
> **Key Point**: 
> The state of the Random instance influences the output of .Next(), so it could be considered stateful **as long as the state of the Random object persists**.

> [!NOTE]
> A single class can support **both** stateful and stateless methods. However, when you need to call stateful methods, you must first create an **instance** of the class so that the   method can access state.

## 🟢 Return values and parameters of methods
> [!NOTE]
> Often times, the terms **'parameter'** and **'argument'** are used interchangeably. However, **'parameter'** refers to the variable that's being used inside the method.
> An **'argument'** is the value that's passed when the method is called.
