// <copyright file="SupplierInvoiceApprovalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The optional body of the submission of a supplier invoice for approval: cost_center_id.
/// </summary>
public sealed class SupplierInvoiceApprovalPayload
{
    private readonly JsonFieldReader _reader;
    private readonly Guid? _costCenterId;

    private SupplierInvoiceApprovalPayload(JsonFieldReader reader, Guid? costCenterId)
    {
        _reader = reader;
        _costCenterId = costCenterId;
    }

    /// <summary>
    /// Reads the body; a missing body is an empty one.
    /// </summary>
    /// <param name="body">The JSON body, or <see langword="null"/> when the request has none.</param>
    /// <returns>The payload.</returns>
    public static SupplierInvoiceApprovalPayload Parse(JsonElement? body)
    {
        var reader = new JsonFieldReader();
        return new SupplierInvoiceApprovalPayload(reader, body is { } element ? reader.ReadGuid(element, "cost_center_id").Value : null);
    }

    /// <summary>
    /// Builds the command once the types are checked.
    /// </summary>
    /// <param name="id">The invoice of the route.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">The body has type errors.</exception>
    public Task<SubmitSupplierInvoiceApprovalCommand> EnsureAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _reader.TypeErrors.Count == 0
            ? Task.FromResult(new SubmitSupplierInvoiceApprovalCommand(id, _costCenterId))
            : throw new RequestValidationException(_reader.TypeErrors);
    }
}
