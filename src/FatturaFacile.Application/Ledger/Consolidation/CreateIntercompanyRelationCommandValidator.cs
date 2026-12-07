// <copyright file="CreateIntercompanyRelationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="CreateIntercompanyRelationCommand"/> (Laravel "StoreIntercompanyRelationRequest"): both companies are required,
/// differ and are members of the group, the tolerance is 0 or more with at most four decimals, the currency is three capital letters
/// and the description is at most 5000 characters.
/// </summary>
public sealed class CreateIntercompanyRelationCommandValidator : AbstractValidator<CreateIntercompanyRelationCommand>
{
    private readonly ConsolidationMemberCheck _members;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateIntercompanyRelationCommandValidator"/> class.
    /// </summary>
    /// <param name="members">The member check.</param>
    public CreateIntercompanyRelationCommandValidator(ConsolidationMemberCheck members)
    {
        _members = members;
        _ = RuleFor(c => c.EntityATenantId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The entity a tenant id field is required.")
            .MustAsync(IsMemberAsync)
            .WithMessage(ConsolidationErrors.NotAMemberMessage)
            .OverridePropertyName("entity_a_tenant_id");
        _ = RuleFor(c => c.EntityBTenantId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The entity b tenant id field is required.")
            .Must((command, value) => value != command.EntityATenantId)
            .WithMessage("The entity b tenant id field and entity a tenant id must be different.")
            .MustAsync(IsMemberAsync)
            .WithMessage(ConsolidationErrors.NotAMemberMessage)
            .OverridePropertyName("entity_b_tenant_id");
        _ = When(c => c.ToleranceAmount is not null, () =>
            RuleFor(c => c.ToleranceAmount)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The tolerance amount field must be at least 0.")
                .Must(value => decimal.Round(value!.Value, IntercompanyRelation.ToleranceDecimals, MidpointRounding.AwayFromZero) == value)
                .WithMessage("The tolerance amount field must have 0-4 decimal places.")
                .OverridePropertyName("tolerance_amount"));
        _ = When(c => c.Currency is not null, () =>
            RuleFor(c => c.Currency)
                .Must(value => value!.Length == ConsolidationGroup.CurrencyLength && value.All(char.IsAsciiLetterUpper))
                .WithMessage("The currency field format is invalid.")
                .OverridePropertyName("currency"));
        _ = RuleFor(c => c.Description)
            .MaximumLength(IntercompanyRelation.DescriptionMaxLength)
            .WithMessage("The description field must not be greater than 5000 characters.")
            .OverridePropertyName("description");
    }

    private Task<bool> IsMemberAsync(CreateIntercompanyRelationCommand command, Guid? tenantId, CancellationToken cancellationToken) =>
        _members.IsMemberOrGroupMissingAsync(command.GroupId, tenantId, cancellationToken);
}
