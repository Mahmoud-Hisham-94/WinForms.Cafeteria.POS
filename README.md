# 🍽️ Cafeteria POS System

A modern, feature-rich Point of Sale (POS) system built with **WinForms** and **C#** for cafeteria and restaurant management. This system provides comprehensive inventory management, sales tracking, and customer service capabilities with a clean, intuitive interface.

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)
![Platform](https://img.shields.io/badge/platform-Windows-lightgrey.svg)
![Status](https://img.shields.io/badge/status-Active-green.svg)

## 📋 Table of Contents

- [Features](#-features)
- [Screenshots](#-screenshots)
- [Technology Stack](#-technology-stack)
- [Architecture](#-architecture)
- [Installation](#-installation)
- [Usage](#-usage)
- [Database Schema](#-database-schema)
- [Configuration](#-configuration)
- [Contributing](#-contributing)
- [License](#-license)
- [Support](#-support)

## ✨ Features

### 🛒 Point of Sale Operations
- **Modern Cashier Interface** - Intuitive, user-friendly POS terminal
- **Real-time Product Search** - Instant search and filtering by name or category
- **Shopping Cart Management** - Add, remove, and modify items with ease
- **Undo/Redo Functionality** - Reverse cart operations with built-in history
- **Quick Checkout Process** - Streamlined transaction completion

### 📊 Inventory Management
- **Real-time Stock Tracking** - Automatic inventory updates with each sale
- **Low Stock Alerts** - Proactive notifications for inventory management
- **Product Management** - Complete CRUD operations for products
- **Category Organization** - Organize products by categories (Food, Beverages, etc.)
- **Inventory Adjustments** - Manual stock adjustments with audit trail

### 📈 Sales Analytics & Reporting
- **Daily Sales Reports** - Comprehensive daily transaction summaries
- **Monthly Analytics** - Long-term sales trend analysis
- **Top Products Report** - Best-selling items identification
- **Category Performance** - Sales analysis by product categories
- **Profit Analysis** - Revenue and profit margin calculations

### 🔐 User Management
- **Role-based Access Control** - Admin and Cashier user roles
- **Secure Authentication** - Login system with credential validation
- **User-specific Interfaces** - Customized UI based on user permissions

### 🧾 Receipt & Documentation
- **Professional Receipt Generation** - Detailed, formatted receipts
- **Automatic Receipt Saving** - Digital receipt storage and management
- **Transaction History** - Complete audit trail of all transactions

### 🎨 Modern UI/UX
- **Material Design Principles** - Clean, modern interface design
- **Responsive Layout** - Optimized for various screen sizes
- **Data Binding** - Efficient data management with BindingSource
- **Error Handling** - Comprehensive error management with user-friendly messages

## 📸 Screenshots

### Login Interface
```
┌─────────────────────────────────┐
│        Cafeteria POS           │
│                                 │
│  Username: [____________]       │
│  Password: [____________]       │
│           [ Login ]             │
└─────────────────────────────────┘
```

### Cashier Interface
```
┌─────────────────────────────────────────────────────────────┐
│  [Search Box] [Category Filter] [Inventory Alerts] [Sales] │
├─────────────────────────────────────────────────────────────┤
│  Products Panel          │  Shopping Cart Panel            │
│  ┌─────────────────────┐ │  ┌─────────────────────────────┐ │
│  │ Product Grid        │ │  │ Cart Items Grid             │ │
│  │ [Add to Cart]       │ │  │ [Remove] [+] [-] [Undo]     │ │
│  └─────────────────────┘ │  │ Total: $15.50 [CHECKOUT]    │ │
│                          │  └─────────────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

## 🛠️ Technology Stack

- **Framework**: .NET 8.0 (WinForms)
- **Language**: C# 12.0
- **Database**: SQL Server with ADO.NET
- **Architecture**: 3-Layer Architecture (DAL, BLL, UI)
- **Validation**: FluentValidation
- **Data Access**: ADO.NET with parameterized queries
- **UI Framework**: Windows Forms with Material Design principles

## 🏗️ Architecture

The application follows a **3-Layer Architecture** pattern:

```
┌─────────────────────────────────────┐
│           UI Layer (WinForms)       │
│  ┌─────────────┐ ┌─────────────────┐│
│  │ Login Form  │ │ Cashier Form    ││
│  │ Manager UI  │ │ Reports Form    ││
│  └─────────────┘ └─────────────────┘│
└─────────────────┬───────────────────┘
                  │
┌─────────────────▼───────────────────┐
│      Business Logic Layer (BLL)     │
│  ┌─────────────┐ ┌─────────────────┐│
│  │ Managers    │ │ Services        ││
│  │ Validators  │ │ Entities        ││
│  └─────────────┘ └─────────────────┘│
└─────────────────┬───────────────────┘
                  │
┌─────────────────▼───────────────────┐
│     Data Access Layer (DAL)         │
│  ┌─────────────┐ ┌─────────────────┐│
│  │ DBManager   │ │ SQL Server      ││
│  │ Repositories│ │ Database        ││
│  └─────────────┘ └─────────────────┘│
└─────────────────────────────────────┘
```

### Key Components

- **DAL (Data Access Layer)**: Database operations with ADO.NET
- **BLL (Business Logic Layer)**: Business rules, validation, and services
- **UI (User Interface Layer)**: WinForms presentation layer

## 🚀 Installation

### Prerequisites

- **Windows 10/11** or Windows Server 2019+
- **.NET 8.0 Runtime** or SDK
- **SQL Server** (Express, Developer, or Standard)
- **Visual Studio 2022** (for development)

### Setup Instructions

1. **Clone the Repository**
   ```bash
   git clone https://github.com/yourusername/cafeteria-pos-system.git
   cd cafeteria-pos-system
   ```

2. **Database Setup**
   - Create a new SQL Server database named `Cafeteria_DB`
   - Run the database scripts (located in `/Database` folder)
   - Update connection string in `appsettings.json`

3. **Build the Application**
   ```bash
   dotnet restore
   dotnet build
   ```

4. **Run the Application**
   ```bash
   dotnet run --project Cafeteria
   ```

### Default Login Credentials

| Role    | Username | Password | Access Level |
|---------|----------|----------|--------------|
| Admin   | `admin`  | `0000`   | Full system access |
| Cashier | `user`   | `1234`   | POS operations only |

## 📖 Usage

### For Cashiers
1. **Login** with cashier credentials
2. **Browse Products** using the search and filter options
3. **Add Items** to the shopping cart
4. **Modify Quantities** using +/- buttons
5. **Process Checkout** and generate receipts
6. **View Inventory Alerts** for low stock items

### For Managers
1. **Login** with admin credentials
2. **Manage Products** - Add, edit, delete products
3. **View Reports** - Access sales analytics and reports
4. **Manage Inventory** - Adjust stock levels and view movements
5. **Monitor Performance** - Track sales trends and profitability

## 🗄️ Database Schema

### Core Tables
- **Products** - Product information and inventory
- **Orders** - Transaction records
- **OrderDetails** - Line items for each order
- **Users** - System user accounts
- **Categories** - Product categorization

### Key Relationships
```sql
Products (1) ←→ (N) OrderDetails
Orders (1) ←→ (N) OrderDetails
Users (1) ←→ (N) Orders
Categories (1) ←→ (N) Products
```

## ⚙️ Configuration

### Database Connection
Update the connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=SERVER;Initial Catalog=Cafeteria_DB;Integrated Security=True"
  }
}
```

### Application Settings
```json
{
  "AppSettings": {
    "ReceiptPath": "C:\\Receipts",
    "LowStockThreshold": 10,
    "EnableInventoryAlerts": true
  }
}
```

## 🤝 Contributing

We welcome contributions! Please follow these steps:

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/AmazingFeature`)
3. **Commit** your changes (`git commit -m 'Add some AmazingFeature'`)
4. **Push** to the branch (`git push origin feature/AmazingFeature`)
5. **Open** a Pull Request

### Development Guidelines
- Follow **C# coding conventions**
- Add **unit tests** for new features
- Update **documentation** as needed
- Ensure **code quality** with proper error handling

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

### Getting Help
- 📧 **Email**: support@cafeteriapos.com
- 💬 **Issues**: [GitHub Issues](https://github.com/yourusername/cafeteria-pos-system/issues)
- 📖 **Documentation**: [Wiki](https://github.com/yourusername/cafeteria-pos-system/wiki)

### Reporting Bugs
Please use the [Issue Tracker](https://github.com/yourusername/cafeteria-pos-system/issues) and include:
- **Operating System** and version
- **.NET version**
- **Steps to reproduce** the issue
- **Expected vs actual behavior**

---

## 🌟 Features Roadmap

- [ ] **Web API Integration** - REST API for mobile apps
- [ ] **Multi-language Support** - Internationalization
- [ ] **Cloud Sync** - Cloud database synchronization
- [ ] **Mobile App** - Companion mobile application
- [ ] **Advanced Analytics** - Machine learning insights
- [ ] **Barcode Scanner** - Hardware integration support

---

<div align="center">

**⭐ Star this repository if you find it helpful!**

Made with ❤️ for the restaurant and cafeteria industry

[⬆ Back to Top](#-cafeteria-pos-system)

</div>
