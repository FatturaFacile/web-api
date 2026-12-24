// <copyright file="GetPeriodicTaxSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Gets the OSS totals and the reporting records of the company.</summary>
public sealed record GetPeriodicTaxSummaryQuery : IRequest<PeriodicSummaryDto>;
