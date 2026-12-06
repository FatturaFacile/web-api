// <copyright file="PeriodCloseTaskPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.FiscalPeriods;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of the close task request bodies of a fiscal period (Laravel "StorePeriodCloseTaskRequest" and
/// "UpdatePeriodCloseTaskStatusRequest").
/// </summary>
public sealed class PeriodCloseTaskPayload
{
    private readonly JsonFieldReader _reader;
    private readonly JsonElement _body;

    private PeriodCloseTaskPayload(JsonFieldReader reader, JsonElement body)
    {
        _reader = reader;
        _body = body;
    }

    /// <summary>
    /// Wraps a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PeriodCloseTaskPayload Parse(JsonElement body) => new(new JsonFieldReader(), body);

    /// <summary>
    /// Builds the command that adds a task and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="periodId">The fiscal period identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<AddPeriodCloseTaskCommand> ToAddAsync(Guid periodId, IValidator<AddPeriodCloseTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = new AddPeriodCloseTaskCommand(periodId)
        {
            Title = _reader.ReadString(_body, "title"),
            Description = _reader.ReadString(_body, "description"),
            IsBlocking = _reader.ReadBoolean(_body, "is_blocking"),
        };
        return _reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Builds the command that changes the status of a task and fails with every field error at once, see
    /// <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="periodId">The fiscal period identifier.</param>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdatePeriodCloseTaskStatusCommand> ToStatusAsync(Guid periodId, Guid taskId, IValidator<UpdatePeriodCloseTaskStatusCommand> validator, CancellationToken cancellationToken)
    {
        var command = new UpdatePeriodCloseTaskStatusCommand(periodId, taskId)
        {
            Status = _reader.ReadString(_body, "status"),
            Note = _reader.ReadString(_body, "note"),
        };
        return _reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
