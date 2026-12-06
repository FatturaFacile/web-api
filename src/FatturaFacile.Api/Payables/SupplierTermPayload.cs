// <copyright file="SupplierTermPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Payables;
using FluentValidation;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// The body of the creation and of the update of a cash-discount agreement: supplier_id, clause, skonto_percentage,
/// skonto_days, net_days, reference, valid_from, valid_to, is_active and notes.
/// </summary>
public sealed class SupplierTermPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SupplierTermInput _input;

    private SupplierTermPayload(JsonFieldReader reader, SupplierTermInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SupplierTermPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new SupplierTermInput
        {
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            Clause = reader.ReadString(body, "clause"),
            SkontoPercentage = reader.ReadDecimal(body, "skonto_percentage"),
            SkontoDays = reader.ReadInt(body, "skonto_days"),
            NetDays = reader.ReadInt(body, "net_days"),
            Reference = reader.ReadString(body, "reference"),
            ValidFrom = reader.ReadString(body, "valid_from"),
            ValidTo = reader.ReadString(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new SupplierTermPayload(reader, input);
    }

    /// <summary>
    /// Builds the creation command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateSupplierTermCommand> EnsureCreateAsync(IValidator<CreateSupplierTermCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateSupplierTermCommand(_input), validator, cancellationToken);

    /// <summary>
    /// Builds the update command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The agreement of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateSupplierTermCommand> EnsureUpdateAsync(Guid id, IValidator<UpdateSupplierTermCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new UpdateSupplierTermCommand(id, _input), validator, cancellationToken);

    /// <summary>
    /// Builds the clause reading query once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<ParseSupplierTermClauseQuery> EnsureParseAsync(IValidator<ParseSupplierTermClauseQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ParseSupplierTermClauseQuery { Clause = _input.Clause }, validator, cancellationToken);
}
