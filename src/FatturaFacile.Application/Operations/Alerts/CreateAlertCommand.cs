// <copyright file="CreateAlertCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Creates an alert ("POST /api/v1/alerts").
/// </summary>
public sealed record CreateAlertCommand : ICommand<AlertDto>, IAlertFields, ITransactionalRequest, IIdempotentRequest
{
    /// <inheritdoc/>
    public Optional<string?> Title { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Message { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Severity { get; init; }

    /// <inheritdoc/>
    public Optional<string?> AlertableType { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> AlertableId { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> StartsAt { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> EndsAt { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    [JsonIgnore]
    public string? IdempotencyKey { get; init; }
}
