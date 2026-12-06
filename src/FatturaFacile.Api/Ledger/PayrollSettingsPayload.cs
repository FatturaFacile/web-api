// <copyright file="PayrollSettingsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of the payroll settings request body (Laravel "UpdatePayrollLedgerSettingRequest").
/// </summary>
public sealed class PayrollSettingsPayload
{
    private readonly JsonFieldReader _reader;
    private readonly UpdatePayrollLedgerSettingsCommand _command;

    private PayrollSettingsPayload(JsonFieldReader reader, UpdatePayrollLedgerSettingsCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static PayrollSettingsPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var accounts = new Dictionary<string, Guid?>(StringComparer.Ordinal);
        foreach (var field in PayrollAccountFields.All)
        {
            var account = reader.ReadGuid(body, field);
            if (account.HasValue)
            {
                accounts[field] = account.Value;
            }
        }

        var command = new UpdatePayrollLedgerSettingsCommand
        {
            Accounts = accounts,
            WageTypeAccounts = ReadWageTypeAccounts(reader, body),
        };
        return new PayrollSettingsPayload(reader, command);
    }

    /// <summary>
    /// Builds the update command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdatePayrollLedgerSettingsCommand> EnsureTypesAsync(IValidator<UpdatePayrollLedgerSettingsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);

    private static Optional<IReadOnlyDictionary<string, Guid?>?> ReadWageTypeAccounts(JsonFieldReader reader, JsonElement body)
    {
        var map = reader.ReadObject(body, PayrollAccountFields.WageTypeAccounts);
        if (!map.HasValue)
        {
            return default;
        }

        if (map.Value is null)
        {
            return new Optional<IReadOnlyDictionary<string, Guid?>?>(value: null);
        }

        var element = JsonSerializer.SerializeToElement(map.Value);
        var accounts = new Dictionary<string, Guid?>(StringComparer.Ordinal);
        foreach (var wageType in map.Value.Keys)
        {
            var account = reader.ReadGuid(element, wageType, PayrollAccountFields.WageTypeAccounts + "." + wageType);
            if (account.HasValue)
            {
                accounts[wageType] = account.Value;
            }
        }

        return new Optional<IReadOnlyDictionary<string, Guid?>?>(accounts);
    }
}
