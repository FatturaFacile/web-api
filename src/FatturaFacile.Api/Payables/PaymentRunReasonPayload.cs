// <copyright file="PaymentRunReasonPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FluentValidation;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// The body of the payment run endpoints that only carry a reason: the rejection (required) and the cancellation (optional).
/// </summary>
public sealed class PaymentRunReasonPayload
{
    private readonly JsonFieldReader _reader;
    private readonly Optional<string?> _reason;

    private PaymentRunReasonPayload(JsonFieldReader reader, Optional<string?> reason)
    {
        _reader = reader;
        _reason = reason;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PaymentRunReasonPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new PaymentRunReasonPayload(reader, reader.ReadString(body, "reason"));
    }

    /// <summary>
    /// Builds the rejection command once the types and the rules are checked.
    /// </summary>
    /// <param name="runId">The run of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RejectPaymentRunCommand> EnsureRejectAsync(Guid runId, IValidator<RejectPaymentRunCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RejectPaymentRunCommand(runId) { Reason = _reason }, validator, cancellationToken);

    /// <summary>
    /// Builds the cancellation command once the types and the rules are checked.
    /// </summary>
    /// <param name="runId">The run of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CancelPaymentRunCommand> EnsureCancelAsync(Guid runId, IValidator<CancelPaymentRunCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CancelPaymentRunCommand(runId) { Reason = _reason }, validator, cancellationToken);
}
