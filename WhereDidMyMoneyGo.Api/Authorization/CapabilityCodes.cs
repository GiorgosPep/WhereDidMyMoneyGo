namespace WhereDidMyMoneyGo.Api.Authorization;

public static class CapabilityCodes
{
    // User
    public const string TransactionsManage = "Transactions.Manage";
    public const string CategoriesManage = "Categories.Manage";
    public const string BudgetsManage = "Budgets.Manage";
    public const string StatisticsView = "Statistics.View";

    // Κοινό
    public const string ProfileManage = "Profile.Manage";

    // Admin
    public const string UsersManage = "Users.Manage";
    public const string GlobalCategoriesManage = "GlobalCategories.Manage";
    public const string RolesManage = "Roles.Manage";

    /// <summary>
    /// Χρησιμοποιείται για να εγγραφεί ένα authorization policy ανά capability.
    /// Όταν προσθέτεις νέο capability, πρόσθεσέ το ΚΑΙ εδώ.
    /// </summary>
    public static readonly string[] All =
    [
        TransactionsManage,
        CategoriesManage,
        BudgetsManage,
        StatisticsView,
        ProfileManage,
        UsersManage,
        GlobalCategoriesManage,
        RolesManage
    ];
}