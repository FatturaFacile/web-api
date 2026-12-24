// <copyright file="DownloadTaxF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Downloads a file of a delegation.</summary>
/// <param name="Id">The delegation.</param>
/// <param name="Kind">"pdf", "quietanza" or anything else for the telematic flow.</param>
public sealed record DownloadTaxF24Query(Guid Id, string Kind) : IQuery<TaxFileDto>;
