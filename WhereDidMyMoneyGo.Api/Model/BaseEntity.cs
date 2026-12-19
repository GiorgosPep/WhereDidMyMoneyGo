namespace WhereDidMyMoneyGo.Api.Model;
public abstract class BaseEntity
{
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime Created { get; set; }
    public DateTime Modified { get; set; }
}
