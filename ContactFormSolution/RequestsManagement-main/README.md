# Contact Form API

## Overview
This project is a simple **.NET 7 Web API** that provides CRUD operations for managing contact forms.  
Each contact form contains:  
- Name  
- Phone  
- Email  
- Departments (array)  
- Message  

Additionally, there is an endpoint for a **monthly report** (simulating a stored procedure result).

---

## Features
- **CRUD Endpoints**: Create, Read, Update, Delete contact forms.  
- **JSON Storage**: Data is stored locally in a `contact_forms.json` file.  
- **Unit Tests**: Basic tests included with xUnit.  
- **CORS Enabled**: Allows cross-domain access.  
- **Error Handling**: Simple try/catch for stability.  
- **Security**: Basic input validation, model binding, and potential to extend with authentication.  

---

## Project Structure
- `Model/` → Data models (`BaseContactForm`, `ContactForm`).  
- `Services/` → Business logic for contact form management.  
- `Controllers/` → Web API endpoints.  
- `Data/` → JSON file storage.  
- `Tests/` → Unit tests with xUnit.  

---

## How to Run
1. Clone the repository.  
2. Open the solution in Visual Studio / VS Code.  
3. Run `dotnet restore` and `dotnet build`.  
4. Start the API with `dotnet run`.  
5. API will be available at: `https://localhost:5001/api/contactform`  

---

## Endpoints
- `GET /api/contactform` → Get all contact forms.  
- `GET /api/contactform/{id}` → Get contact form by id.  
- `POST /api/contactform` → Create a new form.  
- `PUT /api/contactform/{id}` → Update an existing form.  
- `DELETE /api/contactform/{id}` → Delete a form.  
- `GET /api/report/monthly` → Get monthly report (stored procedure simulation).  

---

## Installation & Testing
- Run with `dotnet run`.  
- Execute tests with:  
  ```bash
  dotnet test
