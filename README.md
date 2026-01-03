# Contacts Management System

A Windows Forms desktop application for managing contacts with a three-tier architecture implementation.

## Overview

This application provides a user-friendly interface for creating, reading, updating, and deleting contact information. It demonstrates best practices in layered architecture design with separate presentation, business logic, and data access layers.

## Features

- Add new contacts with detailed information
- Edit existing contact records
- Delete contacts
- View all contacts in a data grid
- Store contact images
- Country selection for contacts
- Date of birth tracking

## Architecture

The application follows a three-tier architecture pattern:

### Presentation Layer (WinForms)
- **MainForm**: Displays all contacts in a DataGridView with context menu options for editing and deleting
- **ContactAddEditForm**: Form for adding new contacts or editing existing ones

### Business Logic Layer
- **clsContact**: Manages contact business logic and operations
- **clsCountry**: Handles country-related business logic
- Supports both Add New and Update modes
- Input validation and business rule enforcement

### Data Access Layer
- **clsContactDataAccess**: Handles all database operations for contacts
- **clsCountryDataAccess**: Manages country data operations
- Parameterized SQL queries to prevent SQL injection
- Proper connection management and resource disposal

## Database Schema

### Contacts Table
- ContactID (Primary Key)
- FirstName
- LastName
- Email
- Phone
- Address
- DateOfBirth
- CountryID (Foreign Key)
- ImagePath

### Countries Table
- CountryID (Primary Key)
- CountryName
- Code
- PhoneCode

## Technologies Used

- C# .NET Framework
- Windows Forms
- ADO.NET for database connectivity
- SQL Server

## Setup Instructions

1. **Database Configuration**
   - Create a SQL Server database named `ContactsDB2`
   - Run the database schema scripts to create the Contacts and Countries tables
   - Update the connection string in `clsDataAccessSettings.cs`:
     ```csharp
     public static string ConnectionString = "Server=YOUR_SERVER;Database=ContactsDB2;User Id=YOUR_USER;Password=YOUR_PASSWORD";
     ```

2. **Build the Solution**
   - Open the solution in Visual Studio
   - Restore NuGet packages if needed
   - Build the solution (F6)

3. **Run the Application**
   - Set the WinForms project as the startup project
   - Press F5 to run

## Project Structure

```
ContactsManagementSystem/
├── Presentation Layer (WinForms)/
│   ├── MainForm.cs
│   ├── ContactAddEditForm.cs
│   └── Designer files
├── Business Logic Layer/
│   ├── clsContact.cs
│   └── clsCountry.cs
└── Data Access Layer/
    ├── clsContactDataAccess.cs
    ├── clsCountryDataAccess.cs
    └── clsDataAccessSettings.cs
```

## Usage

### Adding a Contact
1. Click the "Add New Contact" button on the main form
2. Fill in the contact details
3. Optionally set a contact image
4. Select a country from the dropdown
5. Click "Save"

### Editing a Contact
1. Right-click on a contact in the data grid
2. Select "Edit" from the context menu
3. Modify the contact information
4. Click "Save"

### Deleting a Contact
1. Right-click on a contact in the data grid
2. Select "Delete" from the context menu
3. Confirm the deletion

## Future Enhancements

- Search and filter functionality
- Export contacts to CSV/Excel
- Import contacts from external files
- Contact grouping and categorization
- Email integration
- Backup and restore functionality
- Multi-language support

## License

This project is available for educational purposes.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## Contact

For questions or suggestions, please open an issue in the repository.
