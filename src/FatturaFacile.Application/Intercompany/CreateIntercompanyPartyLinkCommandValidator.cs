// <copyright file="CreateIntercompanyPartyLinkCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="CreateIntercompanyPartyLinkCommand"/>.
/// </summary>
public sealed class CreateIntercompanyPartyLinkCommandValidator : AbstractValidator<CreateIntercompanyPartyLinkCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateIntercompanyPartyLinkCommandValidator"/> class.
    /// </summary>
    public CreateIntercompanyPartyLinkCommandValidator()
    {
        _ = RuleFor(c => c.EntityTenantId)
            .NotNull().WithMessage("The entity tenant id field is required.")
            .OverridePropertyName("entity_tenant_id");
        _ = RuleFor(c => c.CounterpartyTenantId)
            .NotNull().WithMessage("The counterparty tenant id field is required.")
            .OverridePropertyName("counterparty_tenant_id");
        _ = RuleFor(c => c.CounterpartyTenantId)
            .Must((c, v) => v is null || v != c.EntityTenantId).WithMessage("The counterparty tenant id and entity tenant id must be different.")
            .OverridePropertyName("counterparty_tenant_id");
        _ = RuleFor(c => c.ContactId)
            .NotNull().WithMessage("The contact id field is required.")
            .OverridePropertyName("contact_id");
        _ = RuleFor(c => c.Role)
            .NotNull().WithMessage("The role field is required.")
            .Must(v => v is null || IntercompanyVocabulary.PartyRoles.Contains(v, StringComparer.Ordinal)).WithMessage("The selected role is invalid.")
            .OverridePropertyName("role");
    }
}
