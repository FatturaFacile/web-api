// <copyright file="ImportSdiResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// The outcome of the deprecated import endpoint.
/// </summary>
/// <param name="Summary">The summary of the first document of the file.</param>
/// <param name="Created">Whether at least one document was registered now (answered with 201, else with 200).</param>
public sealed record ImportSdiResult(ImportedSdiInvoiceDto Summary, bool Created);
