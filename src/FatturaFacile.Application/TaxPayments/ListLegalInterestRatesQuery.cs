// <copyright file="ListLegalInterestRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Lists the statutory legal interest rates, newest first.</summary>
public sealed record ListLegalInterestRatesQuery : IRequest<IReadOnlyList<LegalInterestRateDto>>;
