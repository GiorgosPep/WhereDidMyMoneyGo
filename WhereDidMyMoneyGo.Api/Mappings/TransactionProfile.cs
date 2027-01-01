using AutoMapper;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Mappings;

/// <summary>
/// AutoMapper configuration for <see cref="Transaction"/>.
/// </summary>
public class TransactionProfile : Profile
{
    private const string UnknownCategoryName = "(άγνωστη κατηγορία)";
    private const string UnknownType = "Unknown";

    public TransactionProfile()
    {
        CreateMap<Transaction, TransactionResponse>()
            .ForCtorParam(nameof(TransactionResponse.CategoryName),
                o => o.MapFrom(s => s.Category != null ? s.Category.Name : UnknownCategoryName))
            .ForCtorParam(nameof(TransactionResponse.Type),
                o => o.MapFrom(s => s.Category != null ? s.Category.Type.ToString() : UnknownType));

        CreateMap<CreateTransactionRequest, Transaction>(MemberList.Source)
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description != null ? s.Description.Trim() : null))
            .ForSourceMember(s => s.Description, o => o.DoNotValidate()); 

        CreateMap<UpdateTransactionRequest, Transaction>(MemberList.Source)
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Description != null ? s.Description.Trim() : null))
            .ForSourceMember(s => s.Description, o => o.DoNotValidate()); 
}
