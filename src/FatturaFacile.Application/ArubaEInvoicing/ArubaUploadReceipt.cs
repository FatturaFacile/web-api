// <copyright file="ArubaUploadReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The answer of Aruba to an invoice file.</summary>
/// <param name="ArubaId">The identifier of the file at Aruba.</param>
/// <param name="Filename">The name Aruba stored the file with.</param>
public sealed record ArubaUploadReceipt(string ArubaId, string Filename);
