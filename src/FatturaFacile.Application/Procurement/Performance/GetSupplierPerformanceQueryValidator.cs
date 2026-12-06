// <copyright file="GetSupplierPerformanceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Validates the period of a performance request.
/// </summary>
public sealed class GetSupplierPerformanceQueryValidator : ProcurementPeriodValidator<GetSupplierPerformanceQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSupplierPerformanceQueryValidator"/> class.
    /// </summary>
    public GetSupplierPerformanceQueryValidator()
        : base(q => q.Input)
    {
    }
}
