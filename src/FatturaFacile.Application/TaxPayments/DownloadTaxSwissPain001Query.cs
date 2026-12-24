// <copyright file="DownloadTaxSwissPain001Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Downloads a payment order.</summary>
/// <param name="ExportId">The export.</param>
public sealed record DownloadTaxSwissPain001Query(Guid ExportId) : IQuery<TaxFileDto>;
