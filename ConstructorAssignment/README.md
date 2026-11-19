# Constructor Assignment

## Project Overview

This beginner-friendly C# console application demonstrates a constant, an
inferred local variable, and constructor chaining. Creating a `Student` with
only a name calls the one-argument constructor, which chains to the constructor
that accepts both the name and age.

## Requirements Demonstrated

- `Student.DefaultAge` is a `const` integer used as the default age.
- `Main()` declares the student object using `var`.
- `Student(string name)` chains to `Student(string name, int age)` with `this(...)`.
- Comments explain each line or block of code.

## How It Works

1. `Main()` creates a student using `new Student("Maya")`.
2. The one-argument constructor forwards the name and `DefaultAge` to the
   two-argument constructor.
3. The two-argument constructor assigns the `Name` and `Age` properties.
4. `Main()` writes those property values to the console.

## How To Run

From this project folder, run:

```powershell
dotnet run --project .\ConstructorAssignment.csproj
```

## Expected Output

```text
Student: Maya
Age: 18
```
