// <copyright file="ExportWipValuationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>Exports the valuation of a period and marks its lines as exported.</summary>
/// <param name="FiscalYear">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="Standard">The accounting standard.</param>
/// <param name="Format">"csv" (default), "json", "xlsx" or "pdf".</param>
public sealed record ExportWipValuationCommand(int? FiscalYear, int? Month, string? Standard, string Format) : ICommand<WipExportFile>, ITransactionalRequest;
