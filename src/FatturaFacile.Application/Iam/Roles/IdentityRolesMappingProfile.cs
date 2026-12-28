// <copyright file="IdentityRolesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The mappings of role management.</summary>
public sealed class IdentityRolesMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IdentityRolesMappingProfile"/> class.
    /// </summary>
    public IdentityRolesMappingProfile()
    {
        _ = CreateMap<RoleFieldPolicy, RoleFieldPolicyDto>();
        _ = CreateMap<Role, RoleDto>()
            .ForMember(d => d.Permissions, o => o.Ignore())
            .ForMember(d => d.AbacRules, o => o.Ignore())
            .ForMember(d => d.FieldPolicies, o => o.Ignore());
    }
}
