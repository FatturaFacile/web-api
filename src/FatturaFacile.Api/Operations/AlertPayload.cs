// <copyright file="AlertPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Operations.Alerts;
using FluentValidation;

namespace FatturaFacile.Api.Operations;

/// <summary>
/// The fields of an alert request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class AlertPayload
{
    private readonly JsonFieldReader _reader;

    private AlertPayload(JsonFieldReader reader)
    {
        _reader = reader;
    }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public Optional<string?> Title { get; private init; }

    /// <summary>
    /// Gets the message.
    /// </summary>
    public Optional<string?> Message { get; private init; }

    /// <summary>
    /// Gets the severity.
    /// </summary>
    public Optional<string?> Severity { get; private init; }

    /// <summary>
    /// Gets the target type alias.
    /// </summary>
    public Optional<string?> AlertableType { get; private init; }

    /// <summary>
    /// Gets the target identifier.
    /// </summary>
    public Optional<Guid?> AlertableId { get; private init; }

    /// <summary>
    /// Gets the start of the visibility window.
    /// </summary>
    public Optional<DateTime?> StartsAt { get; private init; }

    /// <summary>
    /// Gets the end of the visibility window.
    /// </summary>
    public Optional<DateTime?> EndsAt { get; private init; }

    /// <summary>
    /// Gets the activation flag.
    /// </summary>
    public Optional<bool?> IsActive { get; private init; }

    /// <summary>
    /// Gets the JSON type errors, keyed by field.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> TypeErrors => _reader.TypeErrors;

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are collected in <see cref="TypeErrors"/>.</returns>
    public static AlertPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new AlertPayload(reader)
        {
            Title = reader.ReadString(body, "title"),
            Message = reader.ReadString(body, "message"),
            Severity = reader.ReadString(body, "severity"),
            AlertableType = reader.ReadString(body, "alertable_type"),
            AlertableId = reader.ReadGuid(body, "alertable_id"),
            StartsAt = reader.ReadDate(body, "starts_at"),
            EndsAt = reader.ReadDate(body, "ends_at"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypes{T}"/>.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">The payload has type errors.</exception>
    public T EnsureTypes<T>(T command, IValidator<T> validator) => _reader.EnsureTypes(command, validator);

    /// <summary>
    /// Builds the creation command.
    /// </summary>
    /// <returns>The command.</returns>
    public CreateAlertCommand ToCreateCommand() => new()
    {
        Title = Title,
        Message = Message,
        Severity = Severity,
        AlertableType = AlertableType,
        AlertableId = AlertableId,
        StartsAt = StartsAt,
        EndsAt = EndsAt,
        IsActive = IsActive,
    };

    /// <summary>
    /// Builds the update command.
    /// </summary>
    /// <param name="id">The alert identifier.</param>
    /// <returns>The command.</returns>
    public UpdateAlertCommand ToUpdateCommand(Guid id) => new(id)
    {
        Title = Title,
        Message = Message,
        Severity = Severity,
        AlertableType = AlertableType,
        AlertableId = AlertableId,
        StartsAt = StartsAt,
        EndsAt = EndsAt,
        IsActive = IsActive,
    };
}
