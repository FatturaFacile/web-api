// <copyright file="ResolveRetailSyncConflictCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Settles a sync conflict.</summary>
/// <param name="Action">discard, or reassign to book the sale on an open session.</param>
/// <param name="PosSessionId">The session that takes the sale.</param>
/// <param name="Note">How it was settled.</param>
public sealed record ResolveRetailSyncConflictCommand(string? Action, Guid? PosSessionId, string? Note) : IRequest<RetailSyncConflictDto>
{
    /// <summary>Gets the conflict.</summary>
    [JsonIgnore]
    public Guid Id { get; init; }
}
