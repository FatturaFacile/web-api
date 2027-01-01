// <copyright file="DispatchRtiCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;
using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates a dispatch.</summary>
public sealed class DispatchRtiCommandValidator : AbstractValidator<DispatchRtiCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DispatchRtiCommandValidator"/> class.</summary>
    public DispatchRtiCommandValidator()
    {
        _ = RuleFor(c => c.Input.CounterpartyType).NotEmpty().Must(v => RtiVocabulary.CounterpartyTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("counterparty_type");
        _ = RuleFor(c => c.Input.CounterpartyId).NotNull().OverridePropertyName("counterparty_id");
        _ = RuleFor(c => c.Input.Items).NotEmpty().Must(i => i is null || i.Count <= 500).OverridePropertyName("items");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
