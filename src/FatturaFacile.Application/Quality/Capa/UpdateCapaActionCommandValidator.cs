// <copyright file="UpdateCapaActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Validates <see cref="UpdateCapaActionCommand"/>.</summary>
public sealed class UpdateCapaActionCommandValidator : AbstractValidator<UpdateCapaActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCapaActionCommandValidator"/> class.</summary>
    /// <param name="rules">The shared rules.</param>
    public UpdateCapaActionCommandValidator(CapaRules rules)
    {
        this.Check((command, failures) =>
        {
            CapaRules.Check(failures, command, creating: false);
            ContractRules.Text(failures, "implementation_notes", command.ImplementationNotes, Presence.Optional, 4000);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command, cancellationToken));
    }
}
