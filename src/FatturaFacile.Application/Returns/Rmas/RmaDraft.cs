// <copyright file="RmaDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// A return authorisation to check: the customer, the source document, the reason, the day and the lines.
/// </summary>
/// <param name="ContactId">The customer.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="RequestedOn">The day of the request, today when not given.</param>
/// <param name="OverrideWindow">Whether the return is asked after its window.</param>
/// <param name="Lines">The lines.</param>
/// <param name="ExceptRmaId">The return being changed, whose own lines do not count as returned.</param>
public sealed record RmaDraft(
    Guid ContactId,
    Guid? InvoiceId,
    Guid? SalesOrderId,
    string ReasonCode,
    DateOnly? RequestedOn,
    bool OverrideWindow,
    IReadOnlyList<RmaDraftLine> Lines,
    Guid? ExceptRmaId);
