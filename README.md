# CRUD-DataGridView
For my object oriented programming 2 Course
# Inventory Management System (CRUD)

This is my Inventory Management System project for my Object Oriented Programming 2 course. I made it using C# Windows Forms in Visual Studio.

The main purpose of this project is to manage products in an inventory. It allows users to add new products, view them in a DataGridView, update existing products, delete products, and search for specific items.

## Features

### 1. Add Products
- Add new products by entering their ID, name, price, and quantity.
- Choose between General and Perishable products.
- The system checks product information before adding it.
- It does not allow duplicate product IDs.

### 2. View Products
- All products are displayed in a DataGridView.
- The table shows product ID, name, type, price, quantity, final price, stock value, and additional notes.
- Selecting a product from the table loads its information into the form.

### 3. Update Products
- Select a product from the DataGridView.
- Its current information appears in the input fields.
- Make the necessary changes and click the Update button.

### 4. Delete Products
- Select the product you want to remove.
- Click the Delete button.
- A confirmation message appears before the product is deleted.

### 5. Search Products
- Search for products using their ID or name.
- The table filters the results while typing.
- The search is not case-sensitive.

### 6. Perishable Products
The system also has a separate product type for items that have an expiry date.

- Set an expiry date when adding a perishable product.
- The system checks how many days are left before expiry.
- Products expiring within 3 days get a 20% discount.
- Expired products are marked as `EXPIRED`.

### 7. Stock Value
The application also calculates the total value of the inventory.

The calculation is:

`Stock Value = Final Price × Quantity`

The total stock value is displayed on the form.

### 8. Input Validation
Some basic validation is included to avoid incorrect product information.

- Product ID and name cannot be empty.
- Price must be greater than zero.
- Quantity cannot be negative.
- Duplicate product IDs are not allowed.
- The application shows a message when an invalid operation is attempted.

## CRUD Operations

| Operation | Description |
|---|---|
| Create | Add a new product |
| Read | Display products in the DataGridView |
| Update | Edit an existing product |
| Delete | Remove a product from the inventory |

## OOP Concepts Used

I used a few OOP concepts in this project:

**Inheritance:** `GeneralProduct` and `PerishableProduct` inherit from the abstract `Product` class.

**Encapsulation:** Product information is handled through properties, with validation to prevent invalid values.

**Abstraction:** The `Product` class is abstract and contains the common properties and behavior shared by different product types.

**Polymorphism:** The `PerishableProduct` class overrides properties such as `FinalPrice` and `Note` to handle expiry-related calculations.

The class structure looks like this:

```text
Product (Abstract)
    |
    |-- GeneralProduct
    |
    |-- PerishableProduct
```

## Technologies Used

- C#
- Windows Forms
- .NET Framework 4.8
- Visual Studio
- DataGridView

## Project Files

Here is a quick explanation of the main files:

| File | Purpose |
|---|---|
| `Program.cs` | Starts the application |
| `Product.cs` | Base abstract product class |
| `GeneralProduct.cs` | Handles general products |
| `PerishableProduct.cs` | Handles products with expiry dates |
| `Inventory.cs` | Handles inventory operations |
| `InventoryForm.cs` | Contains the main application logic |
| `InventoryForm.Designer.cs` | Contains the form design |

## Screenshots

Screenshots of the application will be added here to show how the different features work.

### Main Application
![Main Application](screenshots/main-screen.png)

### Adding and Viewing Products
![Add and View Products](screenshots/add-products.png)

### Updating Products
![Update Products](screenshots/update-products.png)

### Searching Products
![Search Products](screenshots/search-products.png)

### Perishable Products
![Perishable Products](screenshots/perishable-products.png)

## How to Run the Project

1. Download or clone this repository.
2. Open `InventoryOOP.sln` using Visual Studio.
3. Make sure .NET Framework 4.8 development tools are available.
4. Build the solution.
5. Run the project.

## Sample Data

Some sample products are already included when the application starts:

- Rice 5kg
- Soybean Oil 2L
- Fresh Milk 1L
- Bread

These are added automatically so the inventory table has some data to display when the application opens.

**Note:** This version keeps the inventory data in memory while the application is running. Changes are not saved permanently, so the sample products will load again when the application is restarted.

---

**Course:** Object Oriented Programming 2  
**Language:** C#
