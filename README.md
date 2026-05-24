# Virus Antivirus Application

A simple **C# Windows Forms** project that demonstrates a safe virus/antivirus simulation using the Windows Registry.

> This project does not create a real virus. It only creates a harmless fake registry key for educational purposes.

---

## Project Description

This application simulates how a basic antivirus program can detect and remove a suspicious registry entry.

The program creates a fake virus record inside the Windows Registry under:

```text
HKEY_CURRENT_USER\Software\VirusAntivirusHomework\FakeVirus

Then, the application can scan the registry to check if the fake virus exists and remove it when the user clicks the clean button.

Features
Create a fake virus registry entry
Scan the system for the fake virus
Remove the fake virus from the registry
Show application status using a label
Display all actions in an activity log
Simple and clean Windows Forms interface
Technologies Used
C#
Windows Forms
.NET Framework / .NET Windows Forms
Windows Registry
Visual Studio
How the Application Works
1. Create Virus

When the user clicks the Create Virus button, the program creates a fake registry key:

Software\VirusAntivirusHomework\FakeVirus

It also saves values such as:

VirusName = FakeRegistryVirus
IsInfected = true
2. Scan System

When the user clicks the Scan System button, the program checks if the fake virus registry key exists.

If the key exists, the application shows:

Status: Virus found!

If the key does not exist, the application shows:

Status: System clean
3. Clean Virus

When the user clicks the Clean Virus button, the program deletes the fake virus registry key.

If there is no virus to delete, the application shows:

There is no virus to delete.
Safety Note

This project is only a homework simulation. It does not:

damage the system
delete personal files
disable Windows features
run in the background
create a real virus

The project only uses a harmless test registry path under HKEY_CURRENT_USER.

User Interface

The application contains:

Create Virus button
Scan System button
Clean Virus button
Status label
Activity log TextBox
How to Run
Clone or download this repository.
Open the project in Visual Studio.
Run the project.
Test the buttons in this order:
Scan System
Create Virus
Scan System
Clean Virus
Scan System
Expected Output

After clicking Create Virus:

Status: Fake virus created

After clicking Scan System:

Status: Virus found!

After clicking Clean Virus:

Status: Virus cleaned

After scanning again:

Status: System clean
Purpose of the Project

The purpose of this project is to understand:

how Windows Forms applications work
how buttons and events work in C#
how to read and write simple registry keys
how a basic antivirus detection idea can be simulated safely
Author:
Mohamed Alobaid
