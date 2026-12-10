// <copyright file="CreateAuditExportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// Requests a signed export package of the audit ledger for a window of at most 366 days. A repeated "Idempotency-Key" returns the
/// first export.
/// </summary>
/// <param name="Filters">The window ("from" and "to" are mandatory) and the filters.</param>
/// <param name="IdempotencyKey">The idempotency key of the request.</param>
public sealed record CreateAuditExportCommand(AuditFilterInput Filters, string? IdempotencyKey) : ICommand<CreateAuditExportResult>, ITransactionalRequest;
