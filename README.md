# PRELIM Activity 02 – Eco-Grid Energy Distributor

## Project Overview:

The Eco-Grid Energy Distributor is a C# console-based application designed to simulate energy generation and reporting for Solar Panels and Wind Turbines. The system creates objects representing each energy source, collects input values such as sunlight percentage and wind speed, validates them, and generates both summary and detailed reports in a structured, color-coded console output.

This project demonstrates the practical application of advanced Object-Oriented Programming concepts in C#, including Inheritance, Encapsulation, Polymorphism, Method Overloading, and Robust Exception Handling.

## Objectives:

Implement a class hierarchy using Inheritance.

Protect data using Encapsulation with private fields and public properties.

Demonstrate Polymorphism through overridden GenerateReport() methods.

Generate summary and detailed reports using Method Overloading.

Ensure program Robustness with try-catch-finally blocks.

Display structured and color-coded console output for clarity.

## Features:

✔ Class hierarchy for energy sources with shared base class

✔ Private fields with validation for safe data handling

✔ Overridden and overloaded report methods for flexibility

✔ Exception handling for invalid input (negative values)

✔ Color-coded console output (cyan for properties, yellow for values)

✔ Clean and structured reporting for each energy source

## Core Programming Concepts Used:

Data Types:

string, double, int, bool

Control Structures:

if-else statements for validation

try-catch-finally blocks for exception handling

OOP Concepts:

Encapsulation, Inheritance, Polymorphism, Method Overloading

## Formatting:

Console color styling

Structured report output

## Program Flow:

Object Creation – Create SolarPanel and WindTurbine objects with ID and base output.

Input Validation – Set sunlight percentage or wind speed, validated through encapsulated properties.

Report Generation – Call GenerateReport() for summary and GenerateReport(true) for detailed reports.

Exception Handling – Catch invalid inputs (negative values) and prevent crashes.

Program Termination – Finally block prints “System Shutdown.”

## How to Run:

Open the project in Visual Studio.

Make sure all code is inside Program.cs.

Build and run the project (Ctrl + F5).

Observe the summary and detailed reports in the console.

## Sample Output Includes:

ECO-GRID ENERGY DISTRIBUTOR REPORT

DETAILED SOLAR PANEL REPORT

DETAILED WIND TURBINE REPORT


Author: Junelle F. Dela Cruz

Course: BSIT 3.2

Instructor: Ms. Justin Louise Neypes

Date Submitted: Feb 20, 2026
