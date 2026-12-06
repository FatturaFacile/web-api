// <copyright file="ClosingWorkflowPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Closing;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The ledger book of a year-end closing workflow request (Laravel "ClosingWorkflowRequest"): the "ledger" field of the body or, when
/// the body does not send it, of the query string.
/// </summary>
public sealed class ClosingWorkflowPayload
{
    private readonly JsonFieldReader _reader;
    private readonly string? _ledger;

    private ClosingWorkflowPayload(JsonFieldReader reader, string? ledger)
    {
        _reader = reader;
        _ledger = ledger;
    }

    /// <summary>
    /// Reads the ledger book.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="queryLedger">The "ledger" query string value, if any.</param>
    /// <returns>The payload; type errors are kept for the "To" methods.</returns>
    public static ClosingWorkflowPayload Parse(JsonElement body, string? queryLedger)
    {
        var reader = new JsonFieldReader();
        var ledger = reader.ReadString(body, "ledger");
        return new ClosingWorkflowPayload(reader, ledger.HasValue ? ledger.Value : Normalize(queryLedger));
    }

    /// <summary>
    /// Builds the query that reads the status of the workflow and fails with every field error at once, see
    /// <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<GetClosingWorkflowQuery> ToStatusAsync(Guid id, IValidator<GetClosingWorkflowQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new GetClosingWorkflowQuery(id, _ledger), validator, cancellationToken);

    /// <summary>
    /// Builds the command that runs a stage and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="stage">The stage number.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RunClosingStageCommand> ToRunAsync(Guid id, int stage, IValidator<RunClosingStageCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RunClosingStageCommand(id, stage, _ledger), validator, cancellationToken);

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
