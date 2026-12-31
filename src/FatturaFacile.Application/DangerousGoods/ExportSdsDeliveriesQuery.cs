// <copyright file="ExportSdsDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Exports the delivery ledger as CSV or PDF.</summary>
/// <param name="Filter">The Filter.</param>
/// <param name="Format">The Format.</param>
public sealed record ExportSdsDeliveriesQuery(SdsLedgerFilter Filter, string Format) : IQuery<SafetySheetFile>;
