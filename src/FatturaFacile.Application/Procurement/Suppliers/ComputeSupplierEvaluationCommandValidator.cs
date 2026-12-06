// <copyright file="ComputeSupplierEvaluationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Validates the period of a computed evaluation.
/// </summary>
public sealed class ComputeSupplierEvaluationCommandValidator : ProcurementPeriodValidator<ComputeSupplierEvaluationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ComputeSupplierEvaluationCommandValidator"/> class.
    /// </summary>
    public ComputeSupplierEvaluationCommandValidator()
        : base(c => c.Input)
    {
    }
}
