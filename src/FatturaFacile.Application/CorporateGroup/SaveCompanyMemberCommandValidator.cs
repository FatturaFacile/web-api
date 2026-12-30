// <copyright file="SaveCompanyMemberCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Validates <see cref="SaveCompanyMemberCommand"/>; the user is checked by the handler.</summary>
public sealed class SaveCompanyMemberCommandValidator : AbstractValidator<SaveCompanyMemberCommand>
{
    private static readonly string[] Grantable = [.. CompanyPermissions.All, TenantRoles.Wildcard, CompanyPermissions.CompaniesWildcard];

    /// <summary>Initializes a new instance of the <see cref="SaveCompanyMemberCommandValidator"/> class.</summary>
    public SaveCompanyMemberCommandValidator()
    {
        _ = RuleFor(c => c.UserId).NotEmpty();
        _ = RuleFor(c => c.Role)
            .NotEmpty()
            .Must(role => role is null || CompanyRoles.All.Contains(role, StringComparer.Ordinal))
            .WithMessage("The selected role is invalid.");
        _ = RuleForEach(c => c.Permissions)
            .Must(permission => Grantable.Contains(permission, StringComparer.Ordinal))
            .WithMessage("The selected permission is invalid.");
    }
}
