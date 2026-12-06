// <copyright file="UpdateLedgerSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// Changes the ledger settings of the tenant: only the fields that are present are changed (Laravel
/// "UpdateLedgerSettingsRequest" with "sometimes").
/// </summary>
public sealed record UpdateLedgerSettingsCommand : ICommand<LedgerSettingsDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the account chosen for each posting role; a null account clears the choice.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, Guid?>?> PostingAccounts { get; init; }

    /// <summary>
    /// Gets a value indicating whether "posting_accounts" holds a key that is not a posting role.
    /// </summary>
    public bool HasUnknownPostingRoles { get; init; }

    /// <summary>
    /// Gets whether a manual journal needs the approval of a second person.
    /// </summary>
    public Optional<bool?> ManualJournalApprovalRequired { get; init; }

    /// <summary>
    /// Gets the journal total from which the approval is required.
    /// </summary>
    public Optional<decimal?> ManualJournalApprovalThreshold { get; init; }

    /// <summary>
    /// Gets the provision account of the unrealised exchange gains.
    /// </summary>
    public Optional<Guid?> FxUnrealisedGainProvisionAccountId { get; init; }

    /// <summary>
    /// Gets whether the Swiss imparity principle is enforced.
    /// </summary>
    public Optional<bool?> EnforceSwissImparityPrinciple { get; init; }

    /// <summary>
    /// Gets the treatment of the unrealised exchange gains.
    /// </summary>
    public Optional<string?> UnrealisedGainTreatment { get; init; }

    /// <summary>
    /// Gets a value indicating whether a field of the policy (not of the posting accounts) is present.
    /// </summary>
    public bool HasPolicyChange => new[]
    {
        ManualJournalApprovalRequired.HasValue,
        ManualJournalApprovalThreshold.HasValue,
        FxUnrealisedGainProvisionAccountId.HasValue,
        EnforceSwissImparityPrinciple.HasValue,
        UnrealisedGainTreatment.HasValue,
    }.Contains(value: true);
}
