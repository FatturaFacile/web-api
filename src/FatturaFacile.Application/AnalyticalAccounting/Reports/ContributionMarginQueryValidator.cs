// <copyright file="ContributionMarginQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>Validates <see cref="ContributionMarginQuery"/> (Laravel "ReportQueryRequest").</summary>
public sealed class ContributionMarginQueryValidator : AbstractValidator<ContributionMarginQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ContributionMarginQueryValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public ContributionMarginQueryValidator(CenterLookups lookups)
    {
        this.Check((query, failures) => ReportFilterRules.Check(failures, query.Filter));
        this.CheckLookups((query, failures, cancellationToken) => ReportFilterRules.CheckLookupsAsync(failures, query.Filter, lookups, cancellationToken));
    }
}
