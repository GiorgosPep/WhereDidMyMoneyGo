using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Model;

public class Budget : BaseEntity
{
    public int Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Amount { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // null => συνολικό μηνιαίο budget
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}