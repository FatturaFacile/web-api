// <copyright file="SyncGovRiskControlsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="SyncGovRiskControlsCommand"/>.</summary>
public sealed class SyncGovRiskControlsCommandValidator : AbstractValidator<SyncGovRiskControlsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SyncGovRiskControlsCommandValidator"/> class.</summary>
    public SyncGovRiskControlsCommandValidator()
    {
        _ = RuleFor(c => c.Input.ControlIds).NotNull()
            .Must(ids => ids is null || ids.Count <= 100).WithMessage("At most 100 controls.")
            .Must(ids => ids is null || ids.ToHashSet().Count == ids.Count).WithMessage("The controls must be distinct.")
            .OverridePropertyName("control_ids");
    }
}
