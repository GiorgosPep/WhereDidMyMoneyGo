using AutoMapper;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Mappings;

/// <summary>
/// AutoMapper configuration for <see cref="User"/> (auth, profile and admin views).
/// Email normalization, password hashing and role resolution stay in the services,
/// which set those members on the entity after mapping.
/// </summary>
public class UserProfile : Profile
{
    public UserProfile()
    {
        // ---------- DTO -> entity ----------

        CreateMap<RegisterRequest, User>(MemberList.Source)
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.FirstName.Trim()))
            .ForMember(d => d.LastName, o => o.MapFrom(s => s.LastName.Trim()))
            .ForMember(d => d.Email, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
           
            .ForSourceMember(s => s.FirstName, o => o.DoNotValidate())
            .ForSourceMember(s => s.LastName, o => o.DoNotValidate())
            .ForSourceMember(s => s.Email, o => o.DoNotValidate())
            .ForSourceMember(s => s.Password, o => o.DoNotValidate())
            .ForSourceMember(s => s.Role, o => o.DoNotValidate());

        CreateMap<CreateUserRequest, User>(MemberList.Source)
            .ForMember(d => d.FirstName, o => o.MapFrom(s => s.FirstName.Trim()))
            .ForMember(d => d.LastName, o => o.MapFrom(s => s.LastName.Trim()))
            .ForMember(d => d.Email, o => o.Ignore())
            .ForMember(d => d.Role, o => o.Ignore())
            
            .ForSourceMember(s => s.FirstName, o => o.DoNotValidate())
            .ForSourceMember(s => s.LastName, o => o.DoNotValidate())
            .ForSourceMember(s => s.Email, o => o.DoNotValidate())
            .ForSourceMember(s => s.Password, o => o.DoNotValidate())
            .ForSourceMember(s => s.Role, o => o.DoNotValidate());

        CreateMap<UpdateProfileRequest, User>(MemberList.Source);

        // ---------- entity -> DTO ----------

        
        CreateMap<User, AuthenticatedUser>()
            .ForCtorParam(nameof(AuthenticatedUser.Role), o => o.MapFrom(s => s.Role.Name))
            .ForCtorParam(nameof(AuthenticatedUser.Capabilities), o => o.MapFrom(s => s.Role.RoleCapabilities
                .Select(rc => rc.Capability.Code)
                .OrderBy(code => code)
                .ToList()));

        CreateMap<User, ProfileResponse>()
            .ForCtorParam(nameof(ProfileResponse.Role),
                o => o.MapFrom(s => s.Role != null ? s.Role.Name : string.Empty));

        CreateMap<User, AdminUserResponse>()
            .ForCtorParam(nameof(AdminUserResponse.Role),
                o => o.MapFrom(s => s.Role != null ? s.Role.Name : string.Empty));

        CreateMap<Role, RoleResponse>();
    }
}
