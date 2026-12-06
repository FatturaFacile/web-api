// <copyright file="RunGrIrClosingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Validates the period of a GR/IR closing run.
/// </summary>
public sealed class RunGrIrClosingCommandValidator : GrIrPeriodValidator<RunGrIrClosingCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunGrIrClosingCommandValidator"/> class.
    /// </summary>
    public RunGrIrClosingCommandValidator()
        : base(c => c.Period)
    {
    }
}
