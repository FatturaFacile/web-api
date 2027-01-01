// <copyright file="SupplierInvoiceDecisionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The optional body of the decision on a supplier invoice: comment.
/// </summary>
public sealed class SupplierInvoiceDecisionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly string? _comment;

    private SupplierInvoiceDecisionPayload(JsonFieldReader reader, string? comment)
    {
        _reader = reader;
        _comment = comment;
    }

    /// <summary>
    /// Reads the body; a missing body is an empty one.
    /// </summary>
    /// <param name="body">The JSON body, or <see langword="null"/> when the request has none.</param>
    /// <returns>The payload.</returns>
    public static SupplierInvoiceDecisionPayload Parse(JsonElement? body)
    {
        var reader = new JsonFieldReader();
        return new SupplierInvoiceDecisionPayload(reader, body is { } element ? reader.ReadString(element, "comment").Value : null);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The invoice of the route.</param>
    /// <param name="approve"><see langword="true"/> to approve, <see langword="false"/> to reject.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<DecideSupplierInvoiceApprovalCommand> EnsureAsync(
        Guid id,
        bool approve,
        IValidator<DecideSupplierInvoiceApprovalCommand> validator,
        CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new DecideSupplierInvoiceApprovalCommand(id, approve, _comment), validator, cancellationToken);
}
