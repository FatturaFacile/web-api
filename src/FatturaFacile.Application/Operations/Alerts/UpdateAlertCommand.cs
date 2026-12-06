// <copyright file="UpdateAlertCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Updates the supplied fields of an alert ("PUT|PATCH /api/v1/alerts/{id}").
/// </summary>
/// <param name="Id">The alert identifier.</param>
public sealed record UpdateAlertCommand(Guid Id) : ICommand<AlertDto>, IAlertFields, ITransactionalRequest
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
}
