# 🏫 GestionEcoleLes4Colombes - School Management System

A comprehensive Windows Forms application built with C# and .NET 9.0 for managing all aspects of a school's operations, from student enrollment to teacher assignments and academic tracking.

## 📋 Table of Contents

- [Features](#-features)
- [Screenshots](#-screenshots)
- [Technology Stack](#-technology-stack)
- [Prerequisites](#-prerequisites)
- [Installation](#-installation)
- [Database Setup](#-database-setup)
- [Usage](#-usage)
- [Project Structure](#-project-structure)
- [Database Schema](#-database-schema)
- [Contributing](#-contributing)
- [License](#-license)

## ✨ Features

### 👥 User Management
- **Role-based Access Control**: Admin and Teacher roles with different permissions
- **User Authentication**: Secure login system with password protection
- **Teacher Management**: Complete teacher profile management with specializations

### 🎓 Student Management
- **Student Enrollment**: Comprehensive student registration with parent information
- **Class Assignment**: Flexible student-to-class assignment system
- **Parent-Student Relationships**: Track family connections and contact information

### 📚 Academic Management
- **Level Management**: Organize academic levels (grades) with course schedules
- **Subject Management**: Manage subjects and their associations with levels
- **Class Management**: Create and manage classes with capacity limits
- **Teacher Assignment**: Assign teachers to specific subjects, classes, and academic years

### 📊 Academic Tracking
- **Grade Management**: Record and manage student grades by trimester
- **Attendance Tracking**: Monitor student attendance with detailed reporting
- **Academic Year Management**: Organize everything by academic years

### 💰 Financial Management
- **Payment Tracking**: Monitor tuition payments and payment status
- **Financial Reports**: Track payment statistics and outstanding balances

### 📈 Analytics & Reporting
- **Dashboard**: Comprehensive statistics and visual analytics
- **Charts & Graphs**: Visual representation of academic and financial data
- **Real-time Statistics**: Live updates of school metrics

## 📸 Screenshots

### 🔐 Login System
![Login Screen](docs/admin_screenshoots/login.png)
*Secure authentication with role-based access*

### 📊 Dashboard & Statistics
![Statistics Dashboard](docs/admin_screenshoots/statistics.png)
*Comprehensive analytics and school metrics*

### 👥 User Management
![User Management](docs/admin_screenshoots/usermanagment.png)
*Complete user administration with role management*

### 🎓 Student Enrollment
![Student Inscription](docs/admin_screenshoots/student_inscription.png)
*Student registration with parent information*

### 📚 Class Management
![Class Management](docs/admin_screenshoots/class_managment.png)
*Create and manage classes with capacity limits*

### 📖 Level Management
![Level Management](docs/admin_screenshoots/level_management.png)
*Academic level organization with course schedules*

### 📝 Subject Management
![Subject Management](docs/admin_screenshoots/materiel_management.png)
*Subject and curriculum management*

### 👨‍🏫 Teacher Assignment
![Teacher Assignment](docs/admin_screenshoots/affectation_Enseignant.png)
*Assign teachers to subjects, classes, and academic years*

### 🎯 Student Assignment
![Student Assignment](docs/admin_screenshoots/eleve_affectation.png)
*Assign students to classes for specific academic years*

### 📊 Grade Management
![Grade Management](docs/admin_screenshoots/gestion_note_et_exit.png)
*Comprehensive grade tracking and management*

### ❌ Attendance Management
![Attendance Management](docs/admin_screenshoots/gestion_abcsence.png)
*Track and manage student attendance*

### 🔑 Admin Access
![Full Admin Access](docs/admin_screenshoots/full_access_for_admin.png)
*Complete administrative access to all system features*

## 🛠 Technology Stack

- **Framework**: .NET 9.0
- **UI**: Windows Forms
- **Database**: SQL Server Express
- **Data Access**: ADO.NET with SqlClient
- **Charts**: WinForms.DataVisualization
- **Language**: C# 12.0

## 📋 Prerequisites

- Windows 10/11
- .NET 9.0 Runtime
- SQL Server Express (LocalDB or full instance)
- Visual Studio 2022 (for development)

## 🚀 Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/GestionEcoleLes4Colombes.git
   cd GestionEcoleLes4Colombes
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the application**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

## 🗄 Database Setup

1. **Create the database**
   - Install SQL Server Express
   - Create a new database named `DB_EcoleLes4Colombes`

2. **Update connection string**
   - Modify the connection string in `Outil.cs` if needed:
   ```csharp
   public string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=DB_EcoleLes4Colombes;Integrated Security=True;Trust Server Certificate=True;";
   ```

3. **Database Schema**
   The application uses a comprehensive database schema with the following main entities:
   - **Utilisateur**: User accounts and authentication
   - **Enseignant**: Teacher profiles and specializations
   - **Eleve**: Student information and enrollment
   - **Parent**: Parent/guardian information
   - **Niveau**: Academic levels (grades)
   - **Matiere**: Subjects and curriculum
   - **Classe**: Classes with capacity management
   - **AnneeScolaire**: Academic year organization
   - **AffectationEnseignants**: Teacher assignments
   - **AffectationEleve**: Student class assignments
   - **Note**: Grade tracking by trimester
   - **Absence**: Attendance management
   - **Paiement**: Financial tracking

## 💻 Usage

### First Time Setup
1. Launch the application
2. Use the default admin credentials (if configured)
3. Create your first academic year
4. Set up academic levels and subjects
5. Add teachers and students
6. Assign students to classes

### Daily Operations
- **Teachers**: Access grade management and attendance tracking
- **Administrators**: Full access to all system features
- **Reports**: Generate statistics and analytics from the dashboard

## 📁 Project Structure

```
GestionEcoleLes4Colombes/
├── Control/                    # Custom UI controls
│   ├── TextBoxAlphabetique.cs
│   ├── TextBoxEmail.cs
│   ├── TextBoxPhone.cs
│   └── ...
├── docs/
│   └── admin_screenshoots/     # Application screenshots
├── Resources/                  # Application resources
├── Properties/                 # Project properties
├── AffectationEleves.cs        # Student assignment management
├── AffectationEnseignants.cs   # Teacher assignment management
├── Dashbord.cs                 # Statistics dashboard
├── GestionAbsences.cs          # Attendance management
├── GestionClasses.cs           # Class management
├── GestionMatieres.cs          # Subject management
├── GestionNiveaux.cs           # Level management
├── GestionNotes.cs             # Grade management
├── GestionPaiements.cs         # Payment management
├── GestionUtilisateurs.cs      # User management
├── InscriptionEleves.cs        # Student enrollment
├── Login.cs                    # Authentication
├── Menu.cs                     # Main navigation
├── Outil.cs                    # Database utilities
└── Program.cs                  # Application entry point
```

## 🗃 Database Schema

### 📊 Entity Relationship Diagram
![Database Schema](docs/class_diagram.png)
*Complete database schema showing all entities and their relationships*

The application uses a relational database design with the following key relationships:

- **Users** can be **Teachers** (one-to-one)
- **Students** belong to **Classes** (many-to-many via AffectationEleve)
- **Teachers** are assigned to **Subjects** and **Classes** (many-to-many via AffectationEnseignants)
- **Students** have **Parents** (many-to-many via EleveParent)
- **Classes** belong to **Levels** (many-to-one)
- **Subjects** are associated with **Levels** (many-to-many via NiveauMatiere)
- **Grades** link **Students**, **Subjects**, and **Academic Years**
- **Attendance** tracks **Students** by **Academic Year**

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 📞 Support

For support and questions, please open an issue in the GitHub repository or contact the development team.

---

**Made with ❤️ for educational institutions**
