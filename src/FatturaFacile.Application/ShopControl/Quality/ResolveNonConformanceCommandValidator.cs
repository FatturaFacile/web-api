// <copyright file="ResolveNonConformanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Checks <see cref="ResolveNonConformanceCommand"/>.</summary>
public sealed class ResolveNonConformanceCommandValidator : AbstractValidator<ResolveNonConformanceCommand>
{
    private static readonly string[] Dispositions = ["use_as_is", "rework", "scrap", "return_to_supplier"];

    /// <summary>Initializes a new instance of the <see cref="ResolveNonConformanceCommandValidator"/> class.</summary>
    public ResolveNonConformanceCommandValidator()
    {
        this.Check(Fields);
    }

    private static void Fields(ResolveNonConformanceCommand command, ICollection<ValidationFailure> failures)
    {
        ContractRules.OneOf(failures, "disposition", command.Disposition, Presence.Required, Dispositions);
        ContractRules.Text(failures, "corrective_action", command.CorrectiveAction, Presence.Required, 5000);
    }
}
