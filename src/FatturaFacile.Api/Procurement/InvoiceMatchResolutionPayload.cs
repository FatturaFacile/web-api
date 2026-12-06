// <copyright file="InvoiceMatchResolutionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the resolution of a matching run: reason, expected_credit_amount and line_ids (each action reads its own fields).
/// </summary>
public sealed class InvoiceMatchResolutionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly string? _reason;
    private readonly decimal? _expectedCreditAmount;
    private readonly IReadOnlyList<string>? _lineIds;

    private InvoiceMatchResolutionPayload(JsonFieldReader reader, string? reason, decimal? expectedCreditAmount, IReadOnlyList<string>? lineIds)
    {
        _reader = reader;
        _reason = reason;
        _expectedCreditAmount = expectedCreditAmount;
        _lineIds = lineIds;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static InvoiceMatchResolutionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new InvoiceMatchResolutionPayload(
            reader,
            reader.ReadString(body, "reason").Value,
            reader.ReadDecimal(body, "expected_credit_amount").Value,
            reader.ReadStringList(body, "line_ids").Value);
    }

    /// <summary>
    /// Builds the credit note request once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RequestInvoiceMatchCreditNoteCommand> EnsureCreditNoteAsync(Guid id, IValidator<RequestInvoiceMatchCreditNoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RequestInvoiceMatchCreditNoteCommand(id, _reason, _expectedCreditAmount), validator, cancellationToken);

    /// <summary>
    /// Builds the rematch once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RematchInvoiceMatchCommand> EnsureRematchAsync(Guid id, IValidator<RematchInvoiceMatchCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RematchInvoiceMatchCommand(id, _reason), validator, cancellationToken);

    /// <summary>
    /// Builds the partial resolution once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ResolveInvoiceMatchPartiallyCommand> EnsurePartialAsync(Guid id, IValidator<ResolveInvoiceMatchPartiallyCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ResolveInvoiceMatchPartiallyCommand(id, _reason, _lineIds), validator, cancellationToken);

    /// <summary>
    /// Builds the override once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<OverrideInvoiceMatchCommand> EnsureOverrideAsync(Guid id, IValidator<OverrideInvoiceMatchCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new OverrideInvoiceMatchCommand(id, _reason), validator, cancellationToken);
}
