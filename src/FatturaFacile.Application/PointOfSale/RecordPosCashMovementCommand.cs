// <copyright file="RecordPosCashMovementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Records cash in, cash out or a safe drop, once per client key.</summary>
/// <param name="ClientOfflineUuid">The client key.</param>
/// <param name="Type">"cash_in", "cash_out" or "safe_drop".</param>
/// <param name="Amount">The amount.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Reference">The reference.</param>
/// <param name="OccurredAt">When the cash moved; now when omitted.</param>
public sealed record RecordPosCashMovementCommand(Guid? ClientOfflineUuid, string? Type, decimal? Amount, string? Reason, string? Reference, DateTimeOffset? OccurredAt) : IRequest<PosCashMovementResult>
{
    /// <summary>Gets the shift, taken from the route.</summary>
    [JsonIgnore]
    public Guid SessionId { get; init; }
}
