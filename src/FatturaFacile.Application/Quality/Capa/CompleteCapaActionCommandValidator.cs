// <copyright file="CompleteCapaActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Validates <see cref="CompleteCapaActionCommand"/>.</summary>
public sealed class CompleteCapaActionCommandValidator : AbstractValidator<CompleteCapaActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteCapaActionCommandValidator"/> class.</summary>
    public CompleteCapaActionCommandValidator()
    {
            this.Check((command, failures) => ContractRules.Text(failures, "implementation_notes", command.ImplementationNotes, Presence.Optional, 4000));
    }
}
