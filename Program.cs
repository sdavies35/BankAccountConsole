using BankAccountConsole;

BankAccount checking = new CheckingAccount(
    accountNumber: "CHK-1001",
    ownerName: "Shawn",
    pin: "1234",
    openingBalance: 500m);

BankAccount savings = new SavingsAccount(
    accountNumber: "SAV-2001",
    ownerName: "Shawn",
    pin: "5678",
    openingBalance: 1000m,
    interestRate: 0.02m);

IAccountAuditLogger auditLogger = new AuditLogger();
var employee = new BankEmployee(auditLogger);
bool exitRequested = false;

while (!exitRequested)
{
    Console.Clear();

    DisplayMenu();

    AddEmphasis();
    Console.Write("Enter menu option and press Enter: ");
    ResetColor();
    string? input = Console.ReadLine();

    // Console.ReadLine() returns "" when the user presses Enter
    // without typing anything. Convert that to "\r" so the switch
    // can use your original case "\r" logic.
    if (input == "")
    {
        input = "\r";
    }

    Console.WriteLine();
    Console.WriteLine();

    switch (input)
    {
        case "1":
            DisplayAccountSummary(checking, savings);
            break;

        case "2":
            DepositMoney(checking, savings);
            break;

        case "3":
            WithdrawMoney(checking, savings);
            break;

        case "4":
            ChargeCheckingFee(checking);
            break;

        case "5":
            DisplayMonthlyBenefitOrCost(checking, savings);
            break;

        case "6":
            FreezeAccount(employee, checking, savings);
            break;
        case "7":
            // display HowAppUsesSolid.html in browser
            string filePath = "HowAppUsesSolid.html";
            if (System.IO.File.Exists(filePath))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            else
            {
                Console.WriteLine($"File '{filePath}' not found.");
            }
            break;

        case "\r":
            exitRequested = true;
            Console.WriteLine("Exiting application...");
            break;

        default:
            Console.WriteLine("\tInvalid selection. Please choose a valid menu option.");
            break;
    }

    if (!exitRequested)
    {
        Console.WriteLine();
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }
}

static void DisplayMenu()
{
    SetTitleColor();
    Console.WriteLine("========================================================================");
    Console.WriteLine(" Bank Account SOLID Demo Console Application");
    ResetColor();
    Console.WriteLine(" This application demonstrates SOLID principles using bank accounts.");
    Console.WriteLine(" Your PIN is 1234.");
    SetTitleColor();
    Console.WriteLine("========================================================================");
    ResetColor();
    Console.WriteLine("1. Display account summary");
    Console.WriteLine("2. Deposit money");
    Console.WriteLine("3. Withdraw money");
    Console.WriteLine("4. Apply monthly account adjustment");
    Console.WriteLine("5. Display monthly benefit or cost");
    Console.WriteLine("6. Freeze account");
    Console.WriteLine("7. Tell me about SOLID principles");
    Console.WriteLine("");
    Console.WriteLine("(Press Enter to exit the application.)");
    Console.WriteLine("=========================================================================");
    Console.WriteLine();
}

static void DisplayAccountSummary(BankAccount checking, BankAccount savings)
{
    Console.WriteLine(checking.AccountType);
    Console.WriteLine("----------------");

    string checkingAcctStatus = "Active";
    string savingsAcctStatus = "Active";
    
    if (checking.IsFrozen) checkingAcctStatus = "Frozen";
    if (savings.IsFrozen) savingsAcctStatus = "Frozen";

    Console.WriteLine($"Account Number: {checking.AccountNumber}");
    Console.WriteLine($"Owner: {checking.OwnerName}");
    Console.WriteLine($"Status: {checkingAcctStatus}");
    Console.WriteLine($"Balance: {checking.GetBalance():C}");
    Console.WriteLine();
    Console.WriteLine(savings.AccountType);
    Console.WriteLine("---------------");

    Console.WriteLine($"Account Number: {savings.AccountNumber}");
    Console.WriteLine($"Owner: {savings.OwnerName}");
    Console.WriteLine($"Status: {savingsAcctStatus}");
    Console.WriteLine($"Balance: {savings.GetBalance():C}");
}

static void DepositMoney(BankAccount checking, BankAccount savings)
{
    BankAccount? selectedAccount = SelectAccount(checking, savings);

    if (selectedAccount == null)
    {
        Console.WriteLine("Invalid account selection.");
        return;
    }

    Console.Write("Enter deposit amount greater than 0: ");
    string? amountInput = Console.ReadLine();

    if (!decimal.TryParse(amountInput, out decimal amount))
    {
        Console.WriteLine("");
        Console.WriteLine("Invalid amount.");
    }

    try
    {
        if (amount > 0)
        {
            selectedAccount?.Deposit(amount);
            Console.WriteLine("");
            Console.WriteLine("==================================");
            Console.WriteLine("DEPOSIT SUCCESSFUL");
            Console.WriteLine($"NEW BALANCE: {selectedAccount?.GetBalance():C}");
            Console.WriteLine("==================================");
            Console.WriteLine("");
        }
        else
        {
            Console.WriteLine("");
            Console.WriteLine($"Amount entered: {amount}. Balance unchanged.");
            Console.WriteLine("");
        }

    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Deposit failed: {ex.Message}");
    }
}

static void WithdrawMoney(BankAccount checking, BankAccount savings)
{
    BankAccount? selectedAccount = SelectAccount(checking, savings);

    if (selectedAccount == null)
    {
        Console.WriteLine("Invalid account selection.");
        return;
    }

    Console.Write("Enter withdraw amount: ");
    string? amountInput = Console.ReadLine();

    if (!decimal.TryParse(amountInput, out decimal amount))
    {
        Console.WriteLine("Invalid amount.");
        return;
    }

    Console.Write("Enter PIN: ");
    string? pin = Console.ReadLine();

    bool wasWithdrawn = selectedAccount.Withdraw(amount, pin ?? string.Empty);

    if (wasWithdrawn)
    {
        Console.WriteLine($"Withdraw successful. New balance: {selectedAccount?.GetBalance():C}");
    }
    else
    {
        Console.WriteLine("Withdraw failed. Check the PIN, amount, account status, or available balance.");
    }
}

static void ChargeCheckingFee(BankAccount checking)
{
    if (checking is IMonthlyAdjustableAccount adjustableAccount)
    {
        adjustableAccount.ApplyMonthlyAdjustment();
        Console.WriteLine($"Monthly adjustment applied. New balance: {checking.GetBalance():C}");
    }
    else
    {
        Console.WriteLine("The selected account does not support monthly adjustments.");
    }
}

static void DisplayMonthlyBenefitOrCost(BankAccount checking, BankAccount savings)
{
    Console.WriteLine($"Checking monthly benefit/cost: {checking.CalculateMonthlyBenefitOrCost():C}");
    Console.WriteLine($"Savings monthly benefit/cost: {savings.CalculateMonthlyBenefitOrCost():C}");
}

static void FreezeAccount(BankEmployee employee, BankAccount checking, BankAccount savings)
{
    BankAccount? selectedAccount = SelectAccount(checking, savings);

    if (selectedAccount is null)
    {
        Console.WriteLine("Invalid account selection.");
        return;
    }

    employee.FreezeCustomerAccount(selectedAccount);
    Console.WriteLine($"Account {selectedAccount.AccountNumber} has been frozen.");
}

static BankAccount? SelectAccount(BankAccount checking, BankAccount savings)
{
    Console.WriteLine("Select account:");
    Console.WriteLine("1. Checking");
    Console.WriteLine("2. Savings");
    Console.Write("Account selection: ");

    string? input = Console.ReadLine();

    return input switch
    {
        "1" => checking,
        "2" => savings,
        _ => null
    };
}

static void SetTitleColor() => Console.ForegroundColor = ConsoleColor.Blue;
static void AddEmphasis() => Console.ForegroundColor = ConsoleColor.Yellow;
static void ResetColor() => Console.ResetColor();





