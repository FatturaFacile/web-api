// <copyright file="UpdateWorkCenterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Validates a work center form.</summary>
public sealed class UpdateWorkCenterCommandValidator : AbstractValidator<UpdateWorkCenterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWorkCenterCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public UpdateWorkCenterCommandValidator(WorkCenterReferences references)
    {
        this.Check((command, failures) => WorkCenterRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, command.Id, cancellationToken));
    }
}
