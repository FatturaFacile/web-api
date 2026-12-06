// <copyright file="CommissionStatementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Commissions;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The body of "POST commission-statements": the "from" and "to" dates of the period and the representative.
/// </summary>
public sealed class CommissionStatementPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateCommissionStatementCommand _command;

    private CommissionStatementPayload(JsonFieldReader reader, CreateCommissionStatementCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CommissionStatementPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCommissionStatementCommand
        {
            SalesRepresentativeId = reader.ReadGuid(body, "sales_representative_id"),
            From = reader.ReadDateOnly(body, "from"),
            To = reader.ReadDateOnly(body, "to"),
        };
        return new CommissionStatementPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateCommissionStatementCommand> EnsureTypesAsync(IValidator<CreateCommissionStatementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
