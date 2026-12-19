using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Model;

public class Category : BaseEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public string? Color { get; set; }
    public string? Icon { get; set; }

    // null => γενική κατηγορία (τη διαχειρίζεται ο Admin)
    public int? UserId { get; set; }
    public User? User { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
}