// <copyright file="SaveConsolidationMemberCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="SaveConsolidationMemberCommand"/> (Laravel "StoreConsolidationMemberRequest"): the tenant is required to add a
/// member, must be one the user can access and cannot be in the group already; a change prohibits the tenant. The ownership is above 0 and
/// up to 100, the method and the basis come from their vocabularies, the shift is from -11 to 11 months and the rates have at most four decimals.
/// </summary>
public sealed class SaveConsolidationMemberCommandValidator : AbstractValidator<SaveConsolidationMemberCommand>
{
    private readonly IRepository<ConsolidationMember> _members;
    private readonly ConsolidationTenantDirectory _directory;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveConsolidationMemberCommandValidator"/> class.
    /// </summary>
    /// <param name="members">The member repository.</param>
    /// <param name="directory">The tenant directory.</param>
    public SaveConsolidationMemberCommandValidator(IRepository<ConsolidationMember> members, ConsolidationTenantDirectory directory)
    {
        _members = members;
        _directory = directory;
        _ = When(c => c.MemberId is null, () =>
            RuleFor(c => c.MemberTenantId)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The member tenant id field is required.")
                .MustAsync(TenantIsAccessibleAsync)
                .WithMessage(ConsolidationErrors.TenantInvalidMessage)
                .MustAsync(TenantIsNotYetMemberAsync)
                .WithMessage(ConsolidationErrors.MemberTakenMessage)
                .OverridePropertyName("member_tenant_id"));
        _ = When(c => c.MemberId is not null, () =>
            RuleFor(c => c.MemberTenantId)
                .Null()
                .WithMessage("The member tenant id field is prohibited.")
                .OverridePropertyName("member_tenant_id"));
        _ = RuleFor(c => c.OwnershipPercentage)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The ownership percentage field is required.")
            .Must(value => value > 0)
            .WithMessage("The ownership percentage field must be greater than 0.")
            .Must(value => value <= ConsolidationMember.MaxPercentage)
            .WithMessage("The ownership percentage field must be less than or equal to 100.")
            .Must(value => HasAtMostFourDecimals(value!.Value))
            .WithMessage("The ownership percentage field must have 0-4 decimal places.")
            .OverridePropertyName("ownership_percentage");
        _ = RuleFor(c => c.ConsolidationMethod)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The consolidation method field is required.")
            .Must(value => ConsolidationVocabulary.Has(ConsolidationVocabulary.ConsolidationMethods, value))
            .WithMessage("The selected consolidation method is invalid.")
            .OverridePropertyName("consolidation_method");
        _ = RuleFor(c => c.FiscalYearOffsetMonths)
            .InclusiveBetween(-ConsolidationMember.MaxOffsetMonths, ConsolidationMember.MaxOffsetMonths)
            .WithMessage("The fiscal year offset months field must be between -11 and 11.")
            .OverridePropertyName("fiscal_year_offset_months");
        _ = When(c => c.ConsolidationBasis is not null, () =>
            RuleFor(c => c.ConsolidationBasis)
                .Must(value => ConsolidationVocabulary.Has(ConsolidationVocabulary.ConsolidationBases, value))
                .WithMessage("The selected consolidation basis is invalid.")
                .OverridePropertyName("consolidation_basis"));
        _ = When(c => c.TaxRate is not null, () =>
            RuleFor(c => c.TaxRate)
                .Cascade(CascadeMode.Stop)
                .InclusiveBetween(0m, ConsolidationMember.MaxPercentage)
                .WithMessage("The tax rate field must be between 0 and 100.")
                .Must(value => HasAtMostFourDecimals(value!.Value))
                .WithMessage("The tax rate field must have 0-4 decimal places.")
                .OverridePropertyName("tax_rate"));
    }

    private static bool HasAtMostFourDecimals(decimal value) =>
        decimal.Round(value, ConsolidationMember.PercentageDecimals, MidpointRounding.AwayFromZero) == value;

    private async Task<bool> TenantIsAccessibleAsync(Guid? tenantId, CancellationToken cancellationToken) =>
        tenantId is { } id && await _directory.IsAccessibleAsync(id, cancellationToken).ConfigureAwait(false);

    private async Task<bool> TenantIsNotYetMemberAsync(SaveConsolidationMemberCommand command, Guid? tenantId, CancellationToken cancellationToken) =>
        !await _members.AnyAsync(m => m.GroupId == command.GroupId && m.MemberTenantId == tenantId, cancellationToken).ConfigureAwait(false);
}
