// <copyright file="ThreeWayMatchPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.ThreeWayMatching;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a three-way match: purchase_order_id, purchase_receipt_id, passive_invoice_id and invoice_total_amount, or the
/// reason of the approval of its variance.
/// </summary>
public sealed class ThreeWayMatchPayload
{
    private readonly JsonFieldReader _reader;
    private readonly Guid? _orderId;
    private readonly Guid? _receiptId;
    private readonly Guid? _invoiceId;
    private readonly decimal? _total;
    private readonly string? _reason;

    private ThreeWayMatchPayload(JsonFieldReader reader, Guid? orderId, Guid? receiptId, Guid? invoiceId, decimal? total, string? reason)
    {
        _reader = reader;
        _orderId = orderId;
        _receiptId = receiptId;
        _invoiceId = invoiceId;
        _total = total;
        _reason = reason;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static ThreeWayMatchPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new ThreeWayMatchPayload(
            reader,
            reader.ReadGuid(body, "purchase_order_id").Value,
            reader.ReadGuid(body, "purchase_receipt_id").Value,
            reader.ReadGuid(body, "passive_invoice_id").Value,
            reader.ReadDecimal(body, "invoice_total_amount").Value,
            reader.ReadString(body, "reason").Value);
    }

    /// <summary>
    /// Builds the execution once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ExecuteThreeWayMatchCommand> EnsureExecuteAsync(IValidator<ExecuteThreeWayMatchCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ExecuteThreeWayMatchCommand(_orderId, _receiptId, _invoiceId, _total), validator, cancellationToken);

    /// <summary>
    /// Builds the approval of the variance once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The match of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ApproveThreeWayVarianceCommand> EnsureApprovalAsync(Guid id, IValidator<ApproveThreeWayVarianceCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ApproveThreeWayVarianceCommand(id, _reason), validator, cancellationToken);
}
