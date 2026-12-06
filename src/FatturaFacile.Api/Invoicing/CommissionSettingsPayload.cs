// <copyright file="CommissionSettingsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Commissions;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The body of "PUT commission-settings": the expense and payable account identifiers.
/// </summary>
public sealed class CommissionSettingsPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveCommissionSettingsCommand _command;

    private CommissionSettingsPayload(JsonFieldReader reader, SaveCommissionSettingsCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CommissionSettingsPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCommissionSettingsCommand
        {
            ExpenseAccountId = reader.ReadGuid(body, "expense_account_id"),
            PayableAccountId = reader.ReadGuid(body, "payable_account_id"),
        };
        return new CommissionSettingsPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveCommissionSettingsCommand> EnsureTypesAsync(IValidator<SaveCommissionSettingsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
