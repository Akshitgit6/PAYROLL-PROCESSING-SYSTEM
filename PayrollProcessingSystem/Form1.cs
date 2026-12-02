using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using PayrollCalculator;
using PayrollProcessingSystem.Models;
using PayrollProcessingSystem.Services;

namespace PayrollProcessingSystem
{
    public partial class Form1 : Form
    {
        private readonly EmployeeService employeeService =
            new EmployeeService();

        private readonly PayrollService payrollService =
            new PayrollService();

        private readonly SalaryStatementService statementService =
            new SalaryStatementService();

        private Panel sidebar = null!;
        private Panel header = null!;
        private Panel contentPanel = null!;

        public Form1()
        {
            InitializeComponent();

            Text = "Payroll Processing System";
            Size = new Size(1200, 750);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            CreateMainLayout();
            ShowDashboard();
        }

        // ==========================================
        // MAIN APPLICATION LAYOUT
        // ==========================================

        private void CreateMainLayout()
        {
            header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                BackColor = Color.FromArgb(25, 40, 65)
            };

            Label title = new Label
            {
                Text = "PAYROLL MANAGEMENT SYSTEM",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(25, 20),
                AutoSize = true
            };

            header.Controls.Add(title);

            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Color.FromArgb(35, 50, 75)
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                AutoScroll = true
            };

            Controls.Add(contentPanel);
            Controls.Add(sidebar);
            Controls.Add(header);

            string[] menuItems =
            {
                "Dashboard",
                "Add Employee",
                "Manage Employees",
                "Process Payroll",
                "Salary Statements"
            };

            int y = 40;

            foreach (string item in menuItems)
            {
                Button btn = new Button
                {
                    Text = item,
                    Size = new Size(210, 50),
                    Location = new Point(10, y),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(35, 50, 75),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Cursor = Cursors.Hand
                };

                btn.FlatAppearance.BorderSize = 0;

                btn.Click += (sender, e) =>
                {
                    switch (item)
                    {
                        case "Dashboard":
                            ShowDashboard();
                            break;

                        case "Add Employee":
                            ShowAddEmployee();
                            break;

                        case "Manage Employees":
                            ShowManageEmployees();
                            break;

                        case "Process Payroll":
                            ShowProcessPayroll();
                            break;

                        case "Salary Statements":
                            ShowSalaryStatements();
                            break;
                    }
                };

                sidebar.Controls.Add(btn);
                y += 60;
            }
        }

        // ==========================================
        // DASHBOARD
        // ==========================================

        
        private void ShowDashboard()
        {
            contentPanel.Controls.Clear();

            PayrollDashboardData dashboard =
                payrollService.GetDashboardData();

            Label welcome = new Label
            {
                Text = "Welcome to Payroll Dashboard",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 50, 75),
                Location = new Point(40, 25),
                AutoSize = true
            };

            contentPanel.Controls.Add(welcome);

            // DASHBOARD CARDS

            CreateCard(
                "Total Employees",
                dashboard.TotalEmployees.ToString(),
                40, 100);

            CreateCard(
                "Payroll Processed",
                dashboard.TotalPayrollProcessed.ToString(),
                290, 100);

            CreateCard(
                "Monthly Payroll",
                "₹" + dashboard.MonthlyPayrollTotal.ToString("N2"),
                540, 100);

            // RECENT PAYROLL HEADING

            Label recentHeading = new Label
            {
                Text = "RECENT PAYROLL RECORDS",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 50, 75),
                Location = new Point(40, 275),
                AutoSize = true
            };

            contentPanel.Controls.Add(recentHeading);

            // RECENT PAYROLL GRID

            DataGridView grid = new DataGridView
            {
                Location = new Point(40, 320),
                Size = new Size(850, 250),
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            grid.DataSource = dashboard.RecentRecords;

            contentPanel.Controls.Add(grid);
        }

        private void CreateCard(
            string heading,
            string value,
            int x,
            int y)
        {
            Panel card = new Panel
            {
                Size = new Size(220, 130),
                Location = new Point(x, y),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label headingLabel = new Label
            {
                Text = heading,
                Location = new Point(15, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 11)
            };

            Label valueLabel = new Label
            {
                Text = value,
                Location = new Point(15, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 100, 180)
            };

            card.Controls.Add(headingLabel);
            card.Controls.Add(valueLabel);

            contentPanel.Controls.Add(card);
        }

        // ==========================================
        // ADD EMPLOYEE
        // ==========================================

        private void ShowAddEmployee()
        {
            contentPanel.Controls.Clear();

            Label heading = new Label
            {
                Text = "ADD NEW EMPLOYEE",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Location = new Point(40, 30),
                AutoSize = true,
                ForeColor = Color.FromArgb(35, 50, 75)
            };

            contentPanel.Controls.Add(heading);

            string[] labels =
            {
                "Employee Name",
                "Department",
                "Designation",
                "Basic Salary"
            };

            TextBox[] inputs = new TextBox[4];

            int y = 110;

            for (int i = 0; i < labels.Length; i++)
            {
                Label label = new Label
                {
                    Text = labels[i],
                    Location = new Point(50, y),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 11)
                };

                TextBox textbox = new TextBox
                {
                    Location = new Point(220, y - 5),
                    Width = 300,
                    Font = new Font("Segoe UI", 11)
                };

                inputs[i] = textbox;

                contentPanel.Controls.Add(label);
                contentPanel.Controls.Add(textbox);

                y += 65;
            }

            Button saveButton = new Button
            {
                Text = "SAVE EMPLOYEE",
                Location = new Point(220, 390),
                Size = new Size(150, 45),
                BackColor = Color.FromArgb(35, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            saveButton.Click += (sender, e) =>
            {
                string name = inputs[0].Text.Trim();
                string department = inputs[1].Text.Trim();
                string designation = inputs[2].Text.Trim();

                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(department) ||
                    string.IsNullOrWhiteSpace(designation))
                {
                    MessageBox.Show("Please fill all employee details.");
                    return;
                }

                if (!decimal.TryParse(inputs[3].Text, out decimal salary)
                    || salary <= 0)
                {
                    MessageBox.Show("Enter a valid positive salary.");
                    return;
                }

                Employee employee = new Employee
                {
                    Name = name,
                    Department = department,
                    Designation = designation,
                    BasicSalary = salary
                };

                try
                {
                    employeeService.AddEmployee(employee);

                    MessageBox.Show(
                        "Employee added successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ShowAddEmployee();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            };

            contentPanel.Controls.Add(saveButton);
        }

        // ==========================================
        // MANAGE EMPLOYEES
        // ==========================================

        private void ShowManageEmployees()
        {
            contentPanel.Controls.Clear();

            Label heading = new Label
            {
                Text = "MANAGE EMPLOYEES",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Location = new Point(40, 30),
                AutoSize = true
            };

            DataGridView grid = new DataGridView
            {
                Location = new Point(40, 100),
                Size = new Size(800, 400),
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };

            LoadEmployeeGrid(grid);

            Button updateButton = new Button
            {
                Text = "UPDATE EMPLOYEE",
                Location = new Point(40, 530),
                Size = new Size(180, 45),
                BackColor = Color.FromArgb(35, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            updateButton.Click += (sender, e) =>
            {
                if (grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an employee.");
                    return;
                }

                Employee? selected =
                    grid.SelectedRows[0].DataBoundItem as Employee;

                if (selected == null)
                    return;

                if (ShowEditEmployeeDialog(selected))
                {
                    LoadEmployeeGrid(grid);

                    MessageBox.Show(
                        "Employee updated successfully!",
                        "Success");
                }
            };

            Button deleteButton = new Button
            {
                Text = "DELETE EMPLOYEE",
                Location = new Point(240, 530),
                Size = new Size(180, 45),
                BackColor = Color.FromArgb(190, 55, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            deleteButton.Click += (sender, e) =>
            {
                if (grid.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select an employee.");
                    return;
                }

                Employee? selected =
                    grid.SelectedRows[0].DataBoundItem as Employee;

                if (selected == null)
                    return;

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete " +
                    selected.Name + "?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        employeeService.DeleteEmployee(
                            selected.EmployeeId);

                        LoadEmployeeGrid(grid);

                        MessageBox.Show(
                            "Employee deleted successfully!",
                            "Success");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Delete failed: " + ex.Message);
                    }
                }
            };

            Button refreshButton = new Button
            {
                Text = "REFRESH",
                Location = new Point(440, 530),
                Size = new Size(120, 45),
                BackColor = Color.FromArgb(60, 130, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            refreshButton.Click += (sender, e) =>
            {
                LoadEmployeeGrid(grid);
            };

            contentPanel.Controls.Add(heading);
            contentPanel.Controls.Add(grid);
            contentPanel.Controls.Add(updateButton);
            contentPanel.Controls.Add(deleteButton);
            contentPanel.Controls.Add(refreshButton);
        }

        private void LoadEmployeeGrid(DataGridView grid)
        {
            grid.DataSource = null;
            grid.DataSource = employeeService.GetAllEmployees();
        }

        // ==========================================
        // EDIT EMPLOYEE DIALOG
        // ==========================================

        private bool ShowEditEmployeeDialog(Employee employee)
        {
            using Form editForm = new Form
            {
                Text = "Update Employee",
                Size = new Size(500, 450),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            string[] labels =
            {
                "Employee Name",
                "Department",
                "Designation",
                "Basic Salary"
            };

            string[] values =
            {
                employee.Name,
                employee.Department,
                employee.Designation,
                employee.BasicSalary.ToString()
            };

            TextBox[] inputs = new TextBox[4];

            for (int i = 0; i < labels.Length; i++)
            {
                Label label = new Label
                {
                    Text = labels[i],
                    Location = new Point(35, 40 + (i * 65)),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10)
                };

                TextBox textbox = new TextBox
                {
                    Text = values[i],
                    Location = new Point(190, 35 + (i * 65)),
                    Width = 230,
                    Font = new Font("Segoe UI", 10)
                };

                inputs[i] = textbox;

                editForm.Controls.Add(label);
                editForm.Controls.Add(textbox);
            }

            Button saveButton = new Button
            {
                Text = "UPDATE",
                Location = new Point(190, 320),
                Size = new Size(130, 45),
                BackColor = Color.FromArgb(35, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            saveButton.Click += (sender, e) =>
            {
                string name = inputs[0].Text.Trim();
                string department = inputs[1].Text.Trim();
                string designation = inputs[2].Text.Trim();

                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(department) ||
                    string.IsNullOrWhiteSpace(designation))
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                if (!decimal.TryParse(inputs[3].Text, out decimal salary)
                    || salary <= 0)
                {
                    MessageBox.Show("Enter a valid positive salary.");
                    return;
                }

                try
                {
                    Employee updatedEmployee = new Employee
                    {
                        EmployeeId = employee.EmployeeId,
                        Name = name,
                        Department = department,
                        Designation = designation,
                        BasicSalary = salary
                    };

                    employeeService.UpdateEmployee(updatedEmployee);

                    editForm.DialogResult = DialogResult.OK;
                    editForm.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Update failed: " + ex.Message);
                }
            };

            editForm.Controls.Add(saveButton);

            return editForm.ShowDialog(this) == DialogResult.OK;
        }

        // ==========================================
        // PROCESS PAYROLL
        // ==========================================

        private void ShowProcessPayroll()
        {
            contentPanel.Controls.Clear();

            Label heading = new Label
            {
                Text = "PROCESS EMPLOYEE PAYROLL",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Location = new Point(40, 25),
                AutoSize = true
            };

            contentPanel.Controls.Add(heading);

            Label employeeLabel = new Label
            {
                Text = "Select Employee",
                Location = new Point(45, 100),
                AutoSize = true
            };

            ComboBox employeeCombo = new ComboBox
            {
                Location = new Point(220, 95),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            employeeCombo.DisplayMember = "Name";
            employeeCombo.ValueMember = "EmployeeId";
            employeeCombo.DataSource = employeeService.GetAllEmployees();

            Label monthLabel = new Label
            {
                Text = "Payroll Month",
                Location = new Point(45, 155),
                AutoSize = true
            };

            DateTimePicker monthPicker = new DateTimePicker
            {
                Location = new Point(220, 150),
                Width = 300,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MMMM yyyy",
                ShowUpDown = true
            };

            Label basicLabel = new Label
            {
                Text = "Basic Salary",
                Location = new Point(45, 210),
                AutoSize = true
            };

            TextBox basicSalaryBox = new TextBox
            {
                Location = new Point(220, 205),
                Width = 300,
                ReadOnly = true
            };

            Label resultLabel = new Label
            {
                Location = new Point(45, 350),
                Size = new Size(650, 250),
                Font = new Font("Segoe UI", 11),
                AutoSize = false
            };

            SalaryBreakdown? currentSalary = null;
            int calculatedEmployeeId = -1;
            string calculatedMonth = "";

            employeeCombo.SelectedIndexChanged += (s, e) =>
            {
                currentSalary = null;
                resultLabel.Text = "";

                if (employeeCombo.SelectedItem is Employee emp)
                    basicSalaryBox.Text = emp.BasicSalary.ToString("F2");
                else
                    basicSalaryBox.Clear();
            };

            monthPicker.ValueChanged += (s, e) =>
            {
                currentSalary = null;
                resultLabel.Text = "";
            };

            if (employeeCombo.SelectedItem is Employee first)
                basicSalaryBox.Text = first.BasicSalary.ToString("F2");

            Button calculateButton = new Button
            {
                Text = "CALCULATE SALARY",
                Location = new Point(220, 270),
                Size = new Size(180, 45),
                BackColor = Color.FromArgb(35, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            calculateButton.Click += (s, e) =>
            {
                if (employeeCombo.SelectedItem is not Employee emp)
                {
                    MessageBox.Show("Please select an employee.");
                    return;
                }

                try
                {
                    currentSalary =
                        payrollService.CalculatePayroll(emp.BasicSalary);

                    calculatedEmployeeId = emp.EmployeeId;
                    calculatedMonth = monthPicker.Value.ToString("yyyy-MM");

                    resultLabel.Text =
                        "SALARY BREAKDOWN\n\n" +
                        $"Basic Salary: ₹{currentSalary.BasicSalary:N2}\n" +
                        $"HRA: ₹{currentSalary.HRA:N2}\n" +
                        $"DA: ₹{currentSalary.DA:N2}\n" +
                        $"Allowance: ₹{currentSalary.Allowance:N2}\n" +
                        $"Gross Salary: ₹{currentSalary.GrossSalary:N2}\n" +
                        $"PF: ₹{currentSalary.PF:N2}\n" +
                        $"Tax: ₹{currentSalary.Tax:N2}\n" +
                        $"Total Deductions: ₹{currentSalary.TotalDeductions:N2}\n\n" +
                        $"NET SALARY: ₹{currentSalary.NetSalary:N2}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Calculation failed: " + ex.Message);
                }
            };

            Button saveButton = new Button
            {
                Text = "SAVE PAYROLL",
                Location = new Point(430, 270),
                Size = new Size(150, 45),
                BackColor = Color.FromArgb(30, 140, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            saveButton.Click += (s, e) =>
            {
                if (employeeCombo.SelectedItem is not Employee emp)
                {
                    MessageBox.Show("Please select an employee.");
                    return;
                }

                if (currentSalary == null)
                {
                    MessageBox.Show("Please calculate salary first.");
                    return;
                }

                string selectedMonth =
                    monthPicker.Value.ToString("yyyy-MM");

                if (calculatedEmployeeId != emp.EmployeeId ||
                    calculatedMonth != selectedMonth)
                {
                    MessageBox.Show(
                        "Employee or month changed. Please calculate salary again.");
                    return;
                }

                try
                {
                    payrollService.SavePayroll(
                        emp.EmployeeId,
                        selectedMonth,
                        currentSalary);

                    MessageBox.Show(
                        "Payroll saved successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    currentSalary = null;
                    resultLabel.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Payroll save failed: " + ex.Message);
                }
            };

            contentPanel.Controls.Add(employeeLabel);
            contentPanel.Controls.Add(employeeCombo);
            contentPanel.Controls.Add(monthLabel);
            contentPanel.Controls.Add(monthPicker);
            contentPanel.Controls.Add(basicLabel);
            contentPanel.Controls.Add(basicSalaryBox);
            contentPanel.Controls.Add(calculateButton);
            contentPanel.Controls.Add(saveButton);
            contentPanel.Controls.Add(resultLabel);
        }

        // ==========================================
        // SALARY STATEMENTS
        // ==========================================

        private void ShowSalaryStatements()
        {
            contentPanel.Controls.Clear();

            Label heading = new Label
            {
                Text = "SALARY STATEMENTS",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Location = new Point(40, 25),
                AutoSize = true,
                ForeColor = Color.FromArgb(35, 50, 75)
            };

            Label employeeLabel = new Label
            {
                Text = "Select Employee",
                Location = new Point(45, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            ComboBox employeeCombo = new ComboBox
            {
                Location = new Point(200, 95),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            employeeCombo.DisplayMember = "Name";
            employeeCombo.ValueMember = "EmployeeId";
            employeeCombo.DataSource = employeeService.GetAllEmployees();

            Label monthLabel = new Label
            {
                Text = "Select Month",
                Location = new Point(45, 155),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };

            DateTimePicker monthPicker = new DateTimePicker
            {
                Location = new Point(200, 150),
                Width = 300,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MMMM yyyy",
                ShowUpDown = true
            };

            RichTextBox statementBox = new RichTextBox
            {
                Location = new Point(45, 225),
                Size = new Size(750, 300),
                ReadOnly = true,
                Font = new Font("Consolas", 10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            statementBox.Text =
                "Select an employee and month, then click VIEW STATEMENT.";

            SalaryStatement? currentStatement = null;

            Button viewButton = new Button
            {
                Text = "VIEW STATEMENT",
                Location = new Point(530, 95),
                Size = new Size(160, 45),
                BackColor = Color.FromArgb(35, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            viewButton.Click += (sender, e) =>
            {
                if (employeeCombo.SelectedItem is not Employee employee)
                {
                    MessageBox.Show("Please select an employee.");
                    return;
                }

                string selectedMonth =
                    monthPicker.Value.ToString("yyyy-MM");

                try
                {
                    currentStatement =
                        statementService.GetSalaryStatement(
                            employee.EmployeeId,
                            selectedMonth);

                    if (currentStatement == null)
                    {
                        statementBox.Text =
                            "No salary statement found for the selected employee and month.";

                        return;
                    }

                    statementBox.Text =
                        "========================================\n" +
                        "          PAYROLL MANAGEMENT SYSTEM\n" +
                        "              SALARY STATEMENT\n" +
                        "========================================\n\n" +

                        $"Employee ID       : {currentStatement.EmployeeId}\n" +
                        $"Employee Name     : {currentStatement.EmployeeName}\n" +
                        $"Department        : {currentStatement.Department}\n" +
                        $"Designation       : {currentStatement.Designation}\n" +
                        $"Payroll Month     : {currentStatement.Month}\n\n" +

                        "--------------- EARNINGS ---------------\n" +
                        $"Basic Salary      : Rs. {currentStatement.BasicSalary:N2}\n" +
                        $"HRA               : Rs. {currentStatement.HRA:N2}\n" +
                        $"DA                : Rs. {currentStatement.DA:N2}\n" +
                        $"Allowance         : Rs. {currentStatement.Allowance:N2}\n" +
                        "----------------------------------------\n" +
                        $"Gross Salary      : Rs. {currentStatement.GrossSalary:N2}\n\n" +

                        "-------------- DEDUCTIONS --------------\n" +
                        $"PF                : Rs. {currentStatement.PF:N2}\n" +
                        $"Tax               : Rs. {currentStatement.Tax:N2}\n" +
                        "----------------------------------------\n" +
                        $"Total Deductions  : Rs. {currentStatement.TotalDeductions:N2}\n\n" +

                        "========================================\n" +
                        $"NET SALARY        : Rs. {currentStatement.NetSalary:N2}\n" +
                        "========================================\n";
                }
                catch (Exception ex)
                {
                    currentStatement = null;

                    MessageBox.Show(
                        "Unable to load salary statement:\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            Button previewButton = new Button
            {
                Text = "PRINT PREVIEW",
                Location = new Point(200, 555),
                Size = new Size(160, 45),
                BackColor = Color.FromArgb(70, 90, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            previewButton.Click += (sender, e) =>
            {
                if (currentStatement == null)
                {
                    MessageBox.Show("Please view a salary statement first.");
                    return;
                }

                ShowPrintPreview(statementBox.Text);
            };

            Button printButton = new Button
            {
                Text = "PRINT STATEMENT",
                Location = new Point(390, 555),
                Size = new Size(170, 45),
                BackColor = Color.FromArgb(30, 140, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            printButton.Click += (sender, e) =>
            {
                if (currentStatement == null)
                {
                    MessageBox.Show("Please view a salary statement first.");
                    return;
                }

                PrintSalaryStatement(statementBox.Text);
            };

            contentPanel.Controls.Add(heading);
            contentPanel.Controls.Add(employeeLabel);
            contentPanel.Controls.Add(employeeCombo);
            contentPanel.Controls.Add(monthLabel);
            contentPanel.Controls.Add(monthPicker);
            contentPanel.Controls.Add(viewButton);
            contentPanel.Controls.Add(statementBox);
            contentPanel.Controls.Add(previewButton);
            contentPanel.Controls.Add(printButton);
        }

        // ==========================================
        // PRINT PREVIEW
        // ==========================================

        private void ShowPrintPreview(string statementText)
        {
            using PrintDocument document =
                CreatePrintDocument(statementText);

            using PrintPreviewDialog previewDialog =
                new PrintPreviewDialog();

            previewDialog.Document = document;
            previewDialog.Width = 900;
            previewDialog.Height = 700;

            previewDialog.ShowDialog(this);
        }

        // ==========================================
        // PRINT SALARY STATEMENT
        // ==========================================

        private void PrintSalaryStatement(string statementText)
        {
            using PrintDocument document =
                CreatePrintDocument(statementText);

            using PrintDialog printDialog = new PrintDialog();

            printDialog.Document = document;

            if (printDialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    document.Print();

                    MessageBox.Show(
                        "Salary statement sent to printer successfully!",
                        "Print",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Printing failed: " + ex.Message);
                }
            }
        }

        // ==========================================
        // CREATE PRINT DOCUMENT
        // ==========================================

        private PrintDocument CreatePrintDocument(string statementText)
        {
            PrintDocument document = new PrintDocument();

            document.DocumentName = "Employee Salary Statement";

            document.DefaultPageSettings.Margins =
                new Margins(50, 50, 50, 50);

            document.PrintPage += (sender, e) =>
            {
                using Font printFont =
                    new Font("Consolas", 10);

                RectangleF printArea = e.MarginBounds;

                e.Graphics.DrawString(
                    statementText,
                    printFont,
                    Brushes.Black,
                    printArea);
            };

            return document;
        }
    }
}