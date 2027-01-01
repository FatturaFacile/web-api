// <copyright file="AdjustRtiPoolCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;
using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates a reconciliation.</summary>
public sealed class AdjustRtiPoolCommandValidator : AbstractValidator<AdjustRtiPoolCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AdjustRtiPoolCommandValidator"/> class.</summary>
    public AdjustRtiPoolCommandValidator()
    {
        _ = RuleFor(c => c.Input.CounterpartyType).NotEmpty().Must(v => RtiVocabulary.CounterpartyTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("counterparty_type");
        _ = RuleFor(c => c.Input.CounterpartyId).NotNull().OverridePropertyName("counterparty_id");
        _ = RuleFor(c => c.Input.ContainerTypeId).NotNull().OverridePropertyName("container_type_id");
        _ = RuleFor(c => c.Input.Delta).NotNull().InclusiveBetween(-1_000_000m, 1_000_000m).OverridePropertyName("delta");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
