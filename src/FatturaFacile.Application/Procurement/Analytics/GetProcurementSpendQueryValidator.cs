// <copyright file="GetProcurementSpendQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// Validates <see cref="GetProcurementSpendQuery"/>: the period of the request (Laravel "ProcurementPeriodRequest").
/// </summary>
public sealed class GetProcurementSpendQueryValidator : ProcurementPeriodValidator<GetProcurementSpendQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetProcurementSpendQueryValidator"/> class.
    /// </summary>
    public GetProcurementSpendQueryValidator()
        : base(q => q.Input)
    {
    }
}
