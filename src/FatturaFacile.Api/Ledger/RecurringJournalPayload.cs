// <copyright file="RecurringJournalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Journals;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of a recurring journal request body (Laravel "StoreRecurringJournalRequest"), keeping the JSON type mistakes for the
/// validation step.
/// </summary>
public sealed class RecurringJournalPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateRecurringJournalCommand _command;

    private RecurringJournalPayload(JsonFieldReader reader, CreateRecurringJournalCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static RecurringJournalPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRecurringJournalCommand
        {
            Name = reader.ReadString(body, "name").Value,
            Description = reader.ReadString(body, "description").Value,
            Frequency = reader.ReadString(body, "frequency").Value,
            StartDate = reader.ReadDateOnly(body, "start_date").Value,
            EndDate = reader.ReadDateOnly(body, "end_date").Value,
            ReverseNextDay = reader.ReadBoolean(body, "reverse_next_day").Value,
            Lines = JournalPayload.ReadLines(reader, body).Value,
        };
        return new RecurringJournalPayload(reader, command);
    }

    /// <summary>
    /// Builds the command that changes the status of a template from the body ("status") and fails with the type errors.
    /// </summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ChangeRecurringJournalStatusCommand> ToStatusAsync(Guid id, JsonElement body, IValidator<ChangeRecurringJournalStatusCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ChangeRecurringJournalStatusCommand(id) { Status = reader.ReadString(body, "status").Value };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Builds the create command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateRecurringJournalCommand> EnsureTypesAsync(IValidator<CreateRecurringJournalCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
