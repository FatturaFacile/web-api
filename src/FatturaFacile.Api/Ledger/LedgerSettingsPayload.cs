// <copyright file="LedgerSettingsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of the ledger settings request body (Laravel "UpdateLedgerSettingsRequest").
/// </summary>
public sealed class LedgerSettingsPayload
{
    private readonly JsonFieldReader _reader;
    private readonly UpdateLedgerSettingsCommand _command;

    private LedgerSettingsPayload(JsonFieldReader reader, UpdateLedgerSettingsCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static LedgerSettingsPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var structure = reader.ReadStructure(body, "posting_accounts");
        var (accounts, unknown) = ReadPostingAccounts(reader, structure);
        var command = new UpdateLedgerSettingsCommand
        {
            PostingAccounts = accounts,
            HasUnknownPostingRoles = unknown,
            ManualJournalApprovalRequired = reader.ReadBoolean(body, "manual_journal_approval_required"),
            ManualJournalApprovalThreshold = reader.ReadDecimal(body, "manual_journal_approval_threshold"),
            FxUnrealisedGainProvisionAccountId = reader.ReadGuid(body, "fx_unrealised_gain_provision_account_id"),
            EnforceSwissImparityPrinciple = reader.ReadBoolean(body, "enforce_swiss_imparity_principle"),
            UnrealisedGainTreatment = reader.ReadString(body, "unrealised_gain_treatment"),
        };
        return new LedgerSettingsPayload(reader, command);
    }

    /// <summary>
    /// Builds the update command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateLedgerSettingsCommand> EnsureTypesAsync(IValidator<UpdateLedgerSettingsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);

    private static (Optional<IReadOnlyDictionary<string, Guid?>?> Accounts, bool HasUnknownRoles) ReadPostingAccounts(JsonFieldReader reader, Optional<JsonElement?> structure)
    {
        if (!structure.HasValue)
        {
            return (default, false);
        }

        if (structure.Value is not { } element)
        {
            return (new Optional<IReadOnlyDictionary<string, Guid?>?>(value: null), false);
        }

        var accounts = new Dictionary<string, Guid?>(StringComparer.Ordinal);
        foreach (var role in PostingAccountRoles.All)
        {
            var account = reader.ReadGuid(element, role, "posting_accounts." + role);
            if (account.HasValue)
            {
                accounts[role] = account.Value;
            }
        }

        var unknown = element.ValueKind == JsonValueKind.Array
            ? element.GetArrayLength() > 0
            : HasUnknownProperty(element);
        return (new Optional<IReadOnlyDictionary<string, Guid?>?>(accounts), unknown);
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The object enumerator is a struct whose Dispose is a no-op; foreach disposes it.")]
    private static bool HasUnknownProperty(JsonElement element)
    {
        var unknown = false;
        foreach (var property in element.EnumerateObject())
        {
            unknown |= !PostingAccountRoles.IsValid(property.Name);
        }

        return unknown;
    }
}
