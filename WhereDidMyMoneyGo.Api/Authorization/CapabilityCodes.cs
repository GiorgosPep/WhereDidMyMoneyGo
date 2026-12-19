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
}