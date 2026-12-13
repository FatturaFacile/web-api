// <copyright file="CreateMandateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Validates <see cref="CreateMandateCommand"/>.</summary>
public sealed class CreateMandateCommandValidator : AbstractValidator<CreateMandateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateMandateCommandValidator"/> class.</summary>
    /// <param name="time">The clock.</param>
    public CreateMandateCommandValidator(TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        this.Check((command, failures) =>
        {
            MandateFieldRules.Check(failures, command, Presence.Required, DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime));
            ContractRules.Text(failures, "unique_mandate_reference", command.UniqueMandateReference, Presence.Optional, 35);
        });
    }
}
