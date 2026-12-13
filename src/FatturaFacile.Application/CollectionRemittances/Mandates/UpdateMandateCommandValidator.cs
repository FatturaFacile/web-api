// <copyright file="UpdateMandateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Validates <see cref="UpdateMandateCommand"/>.</summary>
public sealed class UpdateMandateCommandValidator : AbstractValidator<UpdateMandateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateMandateCommandValidator"/> class.</summary>
    /// <param name="time">The clock.</param>
    public UpdateMandateCommandValidator(TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        this.Check((command, failures) =>
        {
            MandateFieldRules.Check(failures, command, Presence.RequiredWhenSent, DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime));
            if (command.UniqueMandateReference.HasValue)
            {
                ContractRules.Add(failures, "unique_mandate_reference", "The unique mandate reference field is prohibited.");
            }
        });
    }
}
