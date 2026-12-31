// <copyright file="EventContracts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox.Contracts;

/// <summary>The contracts of this build. Each has a JSON Schema under "schemas/events".</summary>
public static class EventContracts
{
    /// <summary>Gets the contracts.</summary>
    public static IReadOnlyList<EventContract> All { get; } =
    [
        new(InvoiceIssued.Name, InvoiceIssued.ContractVersion, typeof(InvoiceIssued)),
        new(StockBelowMinimum.Name, StockBelowMinimum.ContractVersion, typeof(StockBelowMinimum)),
        new(CrmLeadCreated.Name, CrmLeadCreated.ContractVersion, typeof(CrmLeadCreated)),
    ];
}
