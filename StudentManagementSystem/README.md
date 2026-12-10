# Student Management System

**Name:** Roxane K-Anne D. Esquejo  
**Section:** BSCS 3-2  

## How to Run and Open

1. Download the folder of the repository on your local machine.
2. Open the StudentManagementSystem folder in your IDE. Ensure the .NET 10 SDK is installed. 
3. In your terminal, enter:
```bash
    dotnet run
```
4. Click **Register** in the navigation bar to register a new student.

## Test Cases

### Test Case 1: Register a valid student and show the record in the list
- **Input:**
  - Student ID: 202401
  - Full Name: Roxane K-Anne Esquejo
  - Course: Computer Science
  - Year Level: 3
  - Email: roxaneesquejo@gmail.com
- **Expected Result:** Form passes validation -> student record is stored -> user is redirected to `Student Index` -> Roxane K-Anne Esquejo appears in the registered students table
- **Actual Result:** Input is successful -> redirected to `/Student/Index` -> student record inputted is displayed in the table.

### Test Case 2: Submit an invalid email address
- **Input:**
  - Student ID: 202402
  - Full Name: Precious Marian Cruz
  - Course: Information Technology
  - Year Level: 2
  - Email: mariancruzmapagmahal123(*&#(*&@
- **Expected Result:** Form cannot be submitted -> "Please enter a valid email address" error message appears -> no record is saved
- **Actual Result:** Validation message "Please enter a valid email address" is displayed under the Email field. The record is not added to the list.

### Test Case 3: Submit Year Level 5
- **Input:**
  - Student ID: 202403
  - Full Name: Joan Aviles
  - Course: Computer Engineering
  - Year Level: 5
  - Email: joanaviles@gmail.com
- **Expected Result:** Form cannot be submitted -> with "Year level must be between 1 and 4" error message appears -> no record is not saved.
- **Actual Result:** Validation message "Year level must be between 1 and 4" is displayed under the Year Level field. The record is not added to the list.