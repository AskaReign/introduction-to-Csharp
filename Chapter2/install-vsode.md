# Install and Configure Visual Studio Code for C# Development

### 🟢 The following .NET CLI command will create a new console application in the specified folder location:
```Bash
dotnet new console -o ./CsharpProjects/TestProject
```
- The **driver:** dotnet in this example.
- The **command:** new console in this example.
- The command **arguments**: -o ./CsharpProjects/TestProject in this example.
- **-o** stands for **output directory**. It specifies where the new project will be created.
> [!NOTE]
> Command **arguments** are optional parameters that can be used to provide additional information.
  
#### The code below will create a new console application in the current working directory
```Bash
dotnet new console 
```

### 🟢 To compile a build of your application, enter the following command at the Terminal command prompt:
```bash
dotnet build
```
- The dotnet build command builds the project and its dependencies into a set of **binaries**. The binaries include the project's code in **Intermediate Language (IL)** files with a **.dll** extension. 
### 🟢 To run your application, enter the following command at the Terminal command prompt:
```bash
dotnet run
```
- This command depends on the dotnet build command to build the code.

### 📔 Notes

