// <copyright file="BillOverdueCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Invoices the penalty of a defective unit that did not come back in time, which only an approver does
/// ("POST /api/v1/returns/advance-replacements/{id}/bill-overdue").
/// </summary>
public sealed record BillOverdueCommand : ICommand<AdvanceReplacementDto>, ITransactionalRequest
{
    /// <summary>Gets the advance replacement.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets whether the penalty is invoiced before the due date (default false).</summary>
    public Optional<bool?> Force { get; init; }
}
