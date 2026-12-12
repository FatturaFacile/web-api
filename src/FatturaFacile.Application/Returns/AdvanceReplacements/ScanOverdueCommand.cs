// <copyright file="ScanOverdueCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Invoices the penalty of every advance replacement whose defective unit is late
/// ("POST /api/v1/returns/advance-replacements/scan-overdue").
/// </summary>
public sealed record ScanOverdueCommand : ICommand<ScanOverdueResultDto>, ITransactionalRequest;
