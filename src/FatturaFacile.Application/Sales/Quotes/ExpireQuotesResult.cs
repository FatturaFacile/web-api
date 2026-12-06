// <copyright file="ExpireQuotesResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// The outcome of the expiry run.
/// </summary>
/// <param name="Expired">The number of quotes moved to expired.</param>
public sealed record ExpireQuotesResult(int Expired);
