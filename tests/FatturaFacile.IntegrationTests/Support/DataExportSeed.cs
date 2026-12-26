// <copyright file="DataExportSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The records of one tenant used by the export tests.</summary>
/// <param name="Contact">The customer.</param>
/// <param name="Invoice">The issued invoice with its XML.</param>
/// <param name="Unsent">The issued invoice without XML.</param>
/// <param name="Purchase">The received invoice.</param>
public sealed record DataExportSeed(Guid Contact, Guid Invoice, Guid Unsent, Guid Purchase);
