// <copyright file="PayableReasonPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FluentValidation;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// The body of the endpoints that only carry a reason: the release of an item and the approval or the rejection of a batch.
/// </summary>
public sealed class PayableReasonPayload
{
    private readonly JsonFieldReader _reader;
    private readonly Optional<string?> _reason;

    private PayableReasonPayload(JsonFieldReader reader, Optional<string?> reason)
    {
        _reader = reader;
        _reason = reason;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PayableReasonPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new PayableReasonPayload(reader, reader.ReadString(body, "reason"));
    }

    /// <summary>
    /// Builds the release command once the types and the rules are checked.
    /// </summary>
    /// <param name="itemId">The item of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReleasePayableItemCommand> EnsureReleaseAsync(Guid itemId, IValidator<ReleasePayableItemCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ReleasePayableItemCommand(itemId) { Reason = _reason }, validator, cancellationToken);

    /// <summary>
    /// Builds the open item release command once the types and the rules are checked.
    /// </summary>
    /// <param name="itemId">The open item.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReleaseOpenItemCommand> EnsureReleaseOpenItemAsync(Guid itemId, IValidator<ReleaseOpenItemCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ReleaseOpenItemCommand(itemId) { Reason = _reason }, validator, cancellationToken);

    /// <summary>
    /// Builds the open item hold command once the types and the rules are checked.
    /// </summary>
    /// <param name="itemId">The open item.</param>
    /// <param name="dispute"><see langword="true"/> for a dispute, <see langword="false"/> for an administrative block.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<HoldOpenItemCommand> EnsureHoldAsync(Guid itemId, bool dispute, IValidator<HoldOpenItemCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new HoldOpenItemCommand(itemId, dispute) { Reason = _reason }, validator, cancellationToken);

    /// <summary>
    /// Builds the approval command once the types and the rules are checked.
    /// </summary>
    /// <param name="batchId">The batch of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ApprovePayableBatchCommand> EnsureApproveAsync(Guid batchId, IValidator<ApprovePayableBatchCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ApprovePayableBatchCommand(batchId) { Reason = _reason }, validator, cancellationToken);

    /// <summary>
    /// Builds the rejection command once the types and the rules are checked.
    /// </summary>
    /// <param name="batchId">The batch of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RejectPayableBatchCommand> EnsureRejectAsync(Guid batchId, IValidator<RejectPayableBatchCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RejectPayableBatchCommand(batchId) { Reason = _reason }, validator, cancellationToken);
}
