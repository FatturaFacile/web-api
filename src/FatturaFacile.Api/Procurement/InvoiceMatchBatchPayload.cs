// <copyright file="InvoiceMatchBatchPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The optional body of the batch matching: supplier_id, limit and include_unreferenced.
/// </summary>
public sealed class InvoiceMatchBatchPayload
{
    private readonly JsonFieldReader _reader;
    private readonly Guid? _supplierId;
    private readonly int? _limit;
    private readonly bool? _includeUnreferenced;

    private InvoiceMatchBatchPayload(JsonFieldReader reader, Guid? supplierId, int? limit, bool? includeUnreferenced)
    {
        _reader = reader;
        _supplierId = supplierId;
        _limit = limit;
        _includeUnreferenced = includeUnreferenced;
    }

    /// <summary>
    /// Reads the body; a missing body is an empty one.
    /// </summary>
    /// <param name="body">The JSON body, or <see langword="null"/> when the request has none.</param>
    /// <returns>The payload.</returns>
    public static InvoiceMatchBatchPayload Parse(JsonElement? body)
    {
        var reader = new JsonFieldReader();
        return body is { } element
            ? new InvoiceMatchBatchPayload(reader, reader.ReadGuid(element, "supplier_id").Value, reader.ReadInt(element, "limit").Value, reader.ReadBoolean(element, "include_unreferenced").Value)
            : new InvoiceMatchBatchPayload(reader, supplierId: null, limit: null, includeUnreferenced: null);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RunInvoiceMatchBatchCommand> EnsureAsync(IValidator<RunInvoiceMatchBatchCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RunInvoiceMatchBatchCommand(_supplierId, _limit, _includeUnreferenced), validator, cancellationToken);
}
