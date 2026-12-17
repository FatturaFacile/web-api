// <copyright file="RecordCostCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Validates <see cref="RecordCostCommand"/>.</summary>
public sealed class RecordCostCommandValidator : AbstractValidator<RecordCostCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordCostCommandValidator"/> class.</summary>
    public RecordCostCommandValidator()
    {
        this.Check((command, failures) => CostingRules.Cost(failures, command));
    }
}
