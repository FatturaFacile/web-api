// <copyright file="FiscalYearActionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.FiscalYears;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of the reopen and the AGM approval request bodies of a fiscal year ("reason" and "resolution_reference").
/// </summary>
public sealed class FiscalYearActionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly JsonElement _body;

    private FiscalYearActionPayload(JsonFieldReader reader, JsonElement body)
    {
        _reader = reader;
        _body = body;
    }

    /// <summary>
    /// Wraps a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static FiscalYearActionPayload Parse(JsonElement body) => new(new JsonFieldReader(), body);

    /// <summary>
    /// Builds the reopen command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReopenFiscalYearCommand> ToReopenAsync(Guid id, IValidator<ReopenFiscalYearCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ReopenFiscalYearCommand(id) { Reason = _reader.ReadString(_body, "reason") }, validator, cancellationToken);

    /// <summary>
    /// Builds the AGM approval command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ApproveFiscalYearAgmCommand> ToApproveAsync(Guid id, IValidator<ApproveFiscalYearAgmCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ApproveFiscalYearAgmCommand(id) { ResolutionReference = _reader.ReadString(_body, "resolution_reference") }, validator, cancellationToken);
}
