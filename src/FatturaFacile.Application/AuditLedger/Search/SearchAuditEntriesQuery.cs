// <copyright file="SearchAuditEntriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AuditLedger.Search;

/// <summary>
/// Searches the audit ledger of the tenant, newest entry first, one cursor page at a time.
/// </summary>
/// <param name="Filters">The filters.</param>
/// <param name="Cursor">The cursor of the page ("meta.next_cursor" of the previous one).</param>
/// <param name="Limit">The page size (1 to 200, 50 by default).</param>
public sealed record SearchAuditEntriesQuery(AuditFilterInput Filters, string? Cursor, string? Limit) : IQuery<AuditEntryPage>;
