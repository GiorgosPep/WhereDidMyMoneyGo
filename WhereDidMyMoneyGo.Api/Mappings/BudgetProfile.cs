using AutoMapper;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Mappings;

/// <summary>
/// AutoMapper configuration for <see cref="Budget"/>.
/// </summary>
public class BudgetProfile : Profile
{
    public BudgetProfile()
    {
        // null Category => overall monthly budget, so CategoryName is null
        CreateMap<Budget, BudgetResponse>()
            .ForCtorParam(nameof(BudgetResponse.CategoryName),
                o => o.MapFrom(s => s.Category != null ? s.Category.Name : null));

        CreateMap<CreateBudgetRequest, Budget>(MemberList.Source);

        CreateMap<UpdateBudgetRequest, Budget>(MemberList.Source);
    }
}
