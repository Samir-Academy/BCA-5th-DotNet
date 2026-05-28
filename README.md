# BCA-5th-DotNet
1. Install .NET SDK on Linux (if not installed)
## 1. Install .NET SDK on Linux (if not installed)
 verify :
 dotnet --version

## 2. Create a New .NET Console Application
Run the following commands:

mkdir HelloWorld
cd HelloWorld
dotnet new console

# Folder structure
├── bin
├── dotnet-lab-works.csproj
├── dotnet-lab-works.sln
├── obj
├── Program.cs      // Main program which contains entry point
├── README.md       // Application documentation
├── unit-2
│   └── 2.1.Test.cs
├── unit-3
│   ├── 3.1.AccessModifier.cs
└── unit-4
    ├── database
        ├── 4.1.1.DbConnection.cs
    ├── delegate
    └── linq

## Naming convestions
- Classes: PascalCase
- variables: camelCase
- methods / functions: camelCase
- static methods: PascalCase (optional)
- Enums: UPPER_SNAKE_CASE
- folder names: kebab-case
- file name: PascalCase (Optionally preceeded byu chapter & program number for readability)


## 3. Edit the Program.cs file
Replace the contents with:

using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Hello, World from .NET Core on Linux!");
    }
}

4. Build the Application
dotnet build

5. Run the Application
dotnet run
You should see:

Hello, World from .NET Core on Linux!

6. Publish for Linux (Optional)
If you want to publish the application as a self-contained executable:

dotnet publish -c Release -r linux-x64 --self-contained true -o publish
Run the compiled binary:

./publish/HelloWorld
mkdir HelloWorld
cd HelloWorld
dotnet new console
![alt text](image.png)


### add sql driver 
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL


dotnet add package <package_name>
