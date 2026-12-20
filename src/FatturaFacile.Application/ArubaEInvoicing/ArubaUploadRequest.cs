// <copyright file="ArubaUploadRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>An invoice file to hand to Aruba.</summary>
/// <param name="Filename">The name of the file.</param>
/// <param name="Content">The XML of the invoice.</param>
public sealed record ArubaUploadRequest(string Filename, ReadOnlyMemory<byte> Content);
