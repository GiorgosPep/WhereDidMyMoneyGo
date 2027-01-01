using AutoMapper;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Mappings;

/// <summary>
/// AutoMapper configuration for <see cref="Category"/>.
/// Validation and normalization (e.g. trimming the name) stay in CategoryService.
/// </summary>
public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryResponse>()
            .ForCtorParam(nameof(CategoryResponse.Type), o => o.MapFrom(s => s.Type.ToString()))
            .ForCtorParam(nameof(CategoryResponse.IsGlobal), o => o.MapFrom(s => s.UserId == null));

        
        CreateMap<CreateCategoryRequest, Category>(MemberList.Source);

        CreateMap<UpdateCategoryRequest, Category>(MemberList.Source);
    }
}
