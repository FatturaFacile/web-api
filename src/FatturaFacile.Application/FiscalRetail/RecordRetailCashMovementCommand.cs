// <copyright file="RecordRetailCashMovementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Records a pay-in, a pay-out or a safe drop on an open session.</summary>
/// <param name="Type">The retail kind.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Reason">Why; required for a pay-out.</param>
/// <param name="ClientOfflineUuid">The key of the movement; one is made when the client sends none.</param>
public sealed record RecordRetailCashMovementCommand(
    string? Type,
    decimal? Amount,
    string? Reason,
    Guid? ClientOfflineUuid = null) : IRequest<RetailCashMovementResult>
{
    /// <summary>Gets the session, taken from the route.</summary>
    [JsonIgnore]
    public Guid SessionId { get; init; }
}
