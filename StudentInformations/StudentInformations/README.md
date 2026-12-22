# SQL CommandBuilder Examples in C#

## Introduction

This project contains practical examples of using SQL CommandBuilder in C# Windows Forms with SQL Server.

The purpose of this project is to learn how to perform basic database operations using SqlCommandBuilder, SqlDataAdapter, and DataTable.

## Technologies Used

- C#
- Windows Forms
- SQL Server
- Visual Studio
- ADO.NET

## Database Information

**Database Name:** StudentDB

**Table Name:** Student

### Table Columns

| Column Name | Data Type | Description        |
| ----------- | --------- | ------------------ |
| StudentID   | INT       | Primary Key        |
| StudentName | NVARCHAR  | Student Name       |
| Department  | NVARCHAR  | Student Department |
| Age         | INT       | Student Age        |

## Examples Included

### 1. Load Data

Retrieves student records from the SQL Server database using SqlDataAdapter.

### 2. Insert Data

Adds new student information to the Student table using SqlCommandBuilder and SqlDataAdapter.

### 3. Delete Data

Deletes student records from the database using SqlCommandBuilder and SqlDataAdapter.

### 4. Clear Data

Clears the TextBox fields in the Windows Form without deleting database records.

## How SQL CommandBuilder Works

1. Create a SQL connection.
2. Create a SqlDataAdapter.
3. Load database records into a DataTable.
4. Create a SqlCommandBuilder using the DataAdapter.
5. Insert or delete records in the DataTable.
6. Use `da.Update(dt)` to save changes to SQL Server.

## Important Classes

- **SqlConnection:** Connects the application to SQL Server.
- **SqlDataAdapter:** Transfers data between SQL Server and DataTable.
- **SqlCommandBuilder:** Automatically generates INSERT and DELETE commands.
- **DataTable:** Stores database records in memory.
- **DataRow:** Represents a single row in a DataTable.

## Project Structure

- Load Data
- Insert Data
- Delete Data
- Clear Data

## Purpose of the Project

This project is created for educational purposes to practice SQL CommandBuilder operations and understand database connectivity using C# and SQL Server.

## Conclusion

Through this project, I learned how to connect C# Windows Forms with SQL Server and perform basic database operations using SqlDataAdapter, DataTable, and SqlCommandBuilder.
