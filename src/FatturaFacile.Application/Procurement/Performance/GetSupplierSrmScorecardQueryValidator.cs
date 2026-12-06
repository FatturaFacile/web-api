// <copyright file="GetSupplierSrmScorecardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Validates the period of an SRM rating request.
/// </summary>
public sealed class GetSupplierSrmScorecardQueryValidator : ProcurementPeriodValidator<GetSupplierSrmScorecardQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSupplierSrmScorecardQueryValidator"/> class.
    /// </summary>
    public GetSupplierSrmScorecardQueryValidator()
        : base(q => q.Input)
    {
    }
}
