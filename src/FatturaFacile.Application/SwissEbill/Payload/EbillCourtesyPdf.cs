// <copyright file="EbillCourtesyPdf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// The human readable PDF that travels inside an eBill.
/// </summary>
/// <param name="Content">The bytes.</param>
/// <param name="FileName">The file name.</param>
public sealed record EbillCourtesyPdf(ReadOnlyMemory<byte> Content, string FileName);
