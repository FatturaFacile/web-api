// <copyright file="ArubaDownloadRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The invoices and the documents of an archive requested from Aruba.</summary>
/// <param name="Direction">The direction of the invoices.</param>
/// <param name="ArubaIds">The identifiers of the files at Aruba.</param>
/// <param name="Types">The documents to include.</param>
public sealed record ArubaDownloadRequest(string Direction, IReadOnlyList<string> ArubaIds, IReadOnlyList<string> Types);
