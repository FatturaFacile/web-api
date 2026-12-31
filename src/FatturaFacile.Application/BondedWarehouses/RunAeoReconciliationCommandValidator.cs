// <copyright file="RunAeoReconciliationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FluentValidation;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Validates <see cref="RunAeoReconciliationCommand"/>.
/// </summary>
public sealed class RunAeoReconciliationCommandValidator : AbstractValidator<RunAeoReconciliationCommand>
{
    private const int MaxChecks = 50;

    /// <summary>Initializes a new instance of the <see cref="RunAeoReconciliationCommandValidator"/> class.</summary>
    public RunAeoReconciliationCommandValidator()
    {
        _ = RuleFor(x => x.AuthorizationId).NotEmpty().OverridePropertyName("authorization_id");
        _ = RuleFor(x => x.PartnerChecks).Must(v => v is null || v.Count <= MaxChecks)
            .WithMessage("The partner checks field must not have more than 50 items.").OverridePropertyName("partner_checks");
        _ = RuleForEach(x => x.PartnerChecks).ChildRules(check =>
        {
            _ = check.RuleFor(c => c.PartnerOrCarrierName).NotEmpty().MaximumLength(190).OverridePropertyName("partner_or_carrier_name");
            _ = check.RuleFor(c => c.PartnerAeoStatus).NotEmpty().Must(v => v is null || BondedWarehouseVocabulary.AeoStatuses.Contains(v, StringComparer.Ordinal))
                .WithMessage("The selected partner aeo status is invalid.").OverridePropertyName("partner_aeo_status");
            _ = check.RuleFor(c => c.SecuritySealVerified).NotNull().OverridePropertyName("security_seal_verified");
            _ = check.RuleFor(c => c.Findings).MaximumLength(2000).OverridePropertyName("findings");
            _ = check.RuleFor(c => c.CorrectiveAction).MaximumLength(2000).OverridePropertyName("corrective_action");
        }).OverridePropertyName("partner_checks");
    }
}
