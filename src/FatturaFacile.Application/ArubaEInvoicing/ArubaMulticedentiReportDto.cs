// <copyright file="ArubaMulticedentiReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The outcome of the request of the usage report.</summary>
/// <param name="Ready">Whether Aruba finished the report; when it did not, ask again later.</param>
/// <param name="Reported">The companies whose report was stored.</param>
public sealed record ArubaMulticedentiReportDto(bool Ready, int Reported);
