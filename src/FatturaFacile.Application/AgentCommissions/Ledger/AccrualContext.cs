// <copyright file="AccrualContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// What the accrual of an invoice needs to know about the sale before it plans the commission of the lines.
/// </summary>
/// <param name="Invoice">The invoice.</param>
/// <param name="Profile">The agent profile of the sale.</param>
/// <param name="Lines">The lines of the invoice, in the order of their identifiers.</param>
/// <param name="Accrued">The lines that already have a primary entry.</param>
/// <param name="CategoryOf">The product category of each product that has one.</param>
/// <param name="ZoneIds">The zones of the customer.</param>
/// <param name="FallbackRate">The rate applied when no rule matches: the default rate of the profile, else the one of the representative.</param>
public sealed record AccrualContext(
    Invoice Invoice,
    AgentProfile Profile,
    IReadOnlyList<InvoiceItem> Lines,
    IReadOnlySet<Guid> Accrued,
    IReadOnlyDictionary<Guid, Guid> CategoryOf,
    IReadOnlyList<Guid> ZoneIds,
    decimal FallbackRate);
