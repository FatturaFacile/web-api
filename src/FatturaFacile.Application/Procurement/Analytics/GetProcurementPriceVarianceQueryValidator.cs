// <copyright file="GetProcurementPriceVarianceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// Validates <see cref="GetProcurementPriceVarianceQuery"/>: the period of the request (Laravel "ProcurementPeriodRequest").
/// </summary>
public sealed class GetProcurementPriceVarianceQueryValidator : ProcurementPeriodValidator<GetProcurementPriceVarianceQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetProcurementPriceVarianceQueryValidator"/> class.
    /// </summary>
    public GetProcurementPriceVarianceQueryValidator()
        : base(q => q.Input)
    {
    }
}
