// <copyright file="GetSrmDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Validates <see cref="GetSrmDashboardQuery"/>: the period of the request (Laravel "ProcurementPeriodRequest").
/// </summary>
public sealed class GetSrmDashboardQueryValidator : ProcurementPeriodValidator<GetSrmDashboardQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSrmDashboardQueryValidator"/> class.
    /// </summary>
    public GetSrmDashboardQueryValidator()
        : base(q => q.Input)
    {
    }
}
