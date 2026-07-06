using LibraryProjectOOP.Entities;

namespace LibraryProjectOOP.Contracts;

internal interface IBorrowable 
{
    bool IsAvailable();
    void Borrow(Member memory, int loanDays = 14);
    decimal Return();
}
