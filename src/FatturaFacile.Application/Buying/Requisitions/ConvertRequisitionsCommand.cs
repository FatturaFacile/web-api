// <copyright file="ConvertRequisitionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Converts quantities of approved requisition lines (of one or several requisitions) into one draft RFQ or purchase order
/// ("POST .../purchase-requisitions/convert", Laravel "ConvertRequisitionsToProcurementHandler").
/// </summary>
public sealed record ConvertRequisitionsCommand : ICommand<ConversionResult>, ITransactionalRequest
{
    /// <summary>Gets the target document ("rfq" or "po").</summary>
    public string? TargetType { get; init; }

    /// <summary>Gets the supplier of the purchase order (required for "po").</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the suppliers invited to the RFQ.</summary>
    public IReadOnlyList<Guid>? SupplierIds { get; init; }

    /// <summary>Gets the title of the RFQ.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the submission deadline of the RFQ.</summary>
    public DateTime? SubmissionDeadline { get; init; }

    /// <summary>Gets the expected delivery date of the document.</summary>
    public DateOnly? ExpectedDeliveryDate { get; init; }

    /// <summary>Gets the notes of the document.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets a value indicating whether lines for the same item become one document line.</summary>
    public bool ConsolidateMatchingItems { get; init; }

    /// <summary>Gets the lines to convert.</summary>
    public IReadOnlyList<ConversionItem>? Items { get; init; }
}
