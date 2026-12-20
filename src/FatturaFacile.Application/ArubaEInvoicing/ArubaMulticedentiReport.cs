// <copyright file="ArubaMulticedentiReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The usage report of the companies of an account.</summary>
/// <param name="Ready">Whether Aruba finished the report.</param>
/// <param name="Usage">The usage of each company; empty while the report is not ready.</param>
public sealed record ArubaMulticedentiReport(bool Ready, IReadOnlyList<ArubaMulticedenteUsage> Usage);
