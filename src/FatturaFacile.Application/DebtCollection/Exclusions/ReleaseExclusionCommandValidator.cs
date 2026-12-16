// <copyright file="ReleaseExclusionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Validates <see cref="ReleaseExclusionCommand"/>.</summary>
public sealed class ReleaseExclusionCommandValidator : AbstractValidator<ReleaseExclusionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReleaseExclusionCommandValidator"/> class.</summary>
    public ReleaseExclusionCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "note", command.Note, Presence.Required, 2000));
    }
}
