using LibraryProjectOOP.Contracts;
using LibraryProjectOOP.Enums;

namespace LibraryProjectOOP.Entities;

// Borrow
// IsAvaible
// Return
public class BookCopy : IDisplayable, IBorrowable
{
    public string CopyId { get; private set; } = null!;

    // CopyCondition values: Good = 1, Fair = 2, Excellent = 3.
    public CopyCondition Condition { get; private set; }

    // CopyStatus values: Available = 1, Borrowed = 2, Damaged = 3.
    public CopyStatus Status { get; private set; }
    public Book Book { get; private set; } = null!;
    public BorrowTransaction? ActiveBorrowTransaction { get; private set; }
    public BookCopy(string copyId, CopyCondition condition, CopyStatus status, Book book)
    {
        CopyId = copyId;
        Condition = condition;
        Status = status;
        Book = book;
    }

    public void Borrow(Member member, int loanDays = 14)
    {
        ArgumentNullException.ThrowIfNull(member);

        if(loanDays <= 0)
            throw new ArgumentOutOfRangeException(nameof(loanDays), "Loan days must be greater than zero.");


        if (!IsAvailable())
            throw new InvalidOperationException($"Copy {CopyId} is not available (status = {Status})");

        Status = CopyStatus.Borrowed;
        ActiveBorrowTransaction = new BorrowTransaction(member,this,loanDays);

        member.AddBorrowTransaction(ActiveBorrowTransaction);
    }
    public bool IsAvailable()
        => Status == CopyStatus.Available;

    public decimal Return()
    {
        if(Status is not CopyStatus.Borrowed)
            throw new InvalidOperationException("Copy is not currently borrowed.");

        if (ActiveBorrowTransaction is null)
            throw new InvalidOperationException($"Copy [{CopyId}] has no active borrow transaction.");

        ActiveBorrowTransaction.MarkReturned(DateOnly.FromDateTime(DateTime.Today));

        decimal fine = ActiveBorrowTransaction.CalculateFine();

        Status = CopyStatus.Available;

        ActiveBorrowTransaction = null;

        return fine;
    }

    public string DisplayInformations()
      => $"Copy [{CopyId}] - {Book.Title} | Condition: {Condition} | {Status}";
}