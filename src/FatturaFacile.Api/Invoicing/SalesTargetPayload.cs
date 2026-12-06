// <copyright file="SalesTargetPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Commissions;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The body of "POST sales-targets".
/// </summary>
public sealed class SalesTargetPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveSalesTargetCommand _command;

    private SalesTargetPayload(JsonFieldReader reader, SaveSalesTargetCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SalesTargetPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveSalesTargetCommand
        {
            SalesRepresentativeId = reader.ReadGuid(body, "sales_representative_id"),
            SalesTeamId = reader.ReadGuid(body, "sales_team_id"),
            PeriodStart = reader.ReadDateOnly(body, "period_start"),
            PeriodEnd = reader.ReadDateOnly(body, "period_end"),
            TargetAmount = reader.ReadDecimal(body, "target_amount"),
            Currency = reader.ReadString(body, "currency"),
        };
        return new SalesTargetPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveSalesTargetCommand> EnsureTypesAsync(IValidator<SaveSalesTargetCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
