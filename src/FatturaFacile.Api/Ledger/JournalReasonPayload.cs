// <copyright file="JournalReasonPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Journals;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of the reject and reverse requests (Laravel "RejectJournalEntryRequest" and "ReverseJournalEntryRequest"): a reason and,
/// for the reversal, the reversal date.
/// </summary>
public sealed class JournalReasonPayload
{
    private readonly JsonFieldReader _reader;
    private readonly string? _reason;
    private readonly DateOnly? _date;

    private JournalReasonPayload(JsonFieldReader reader, string? reason, DateOnly? date)
    {
        _reader = reader;
        _reason = reason;
        _date = date;
    }

    /// <summary>
    /// Reads the payload from a JSON body; the body of a reversal may be empty.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for the build step.</returns>
    public static JournalReasonPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new JournalReasonPayload(
            reader,
            reader.ReadString(body, "reason").Value,
            reader.ReadDateOnly(body, "reversal_date").Value);
    }

    /// <summary>
    /// Builds the reject command and fails with every field error at once.
    /// </summary>
    /// <param name="id">The journal.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RejectJournalCommand> ToRejectAsync(Guid id, IValidator<RejectJournalCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RejectJournalCommand(id) { Reason = _reason }, validator, cancellationToken);

    /// <summary>
    /// Builds the reverse command and fails with every field error at once.
    /// </summary>
    /// <param name="id">The journal.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReverseJournalCommand> ToReverseAsync(Guid id, IValidator<ReverseJournalCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ReverseJournalCommand(id) { Reason = _reason, ReversalDate = _date }, validator, cancellationToken);
}
