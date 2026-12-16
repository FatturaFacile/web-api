// <copyright file="CreateWorkCenterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Validates a work center form.</summary>
public sealed class CreateWorkCenterCommandValidator : AbstractValidator<CreateWorkCenterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkCenterCommandValidator"/> class.</summary>
    /// <param name="references">The references.</param>
    public CreateWorkCenterCommandValidator(WorkCenterReferences references)
    {
        this.Check((command, failures) => WorkCenterRules.Check(failures, command, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => references.CheckAsync(failures, command, id: null, cancellationToken));
    }
}
