// <copyright file="PreviewGrIrClosingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Validates the period of a GR/IR closing preview.
/// </summary>
public sealed class PreviewGrIrClosingQueryValidator : GrIrPeriodValidator<PreviewGrIrClosingQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewGrIrClosingQueryValidator"/> class.
    /// </summary>
    public PreviewGrIrClosingQueryValidator()
        : base(q => q.Period)
    {
    }
}
