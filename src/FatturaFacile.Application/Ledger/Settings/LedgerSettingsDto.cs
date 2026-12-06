// <copyright file="LedgerSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// The ledger settings of the tenant (Laravel "LedgerSettingsService::show"): the posting accounts of every role and the policy
/// of the manual journals and of the unrealised exchange gains.
/// </summary>
/// <param name="PostingAccounts">The posting account of every role, keyed by role.</param>
/// <param name="ManualJournalApprovalRequired">Whether a manual journal needs the approval of a second person.</param>
/// <param name="ManualJournalApprovalThreshold">The journal total from which the approval is required, with four decimals.</param>
/// <param name="FxUnrealisedGainProvisionAccountId">The provision account of the unrealised exchange gains.</param>
/// <param name="EnforceSwissImparityPrinciple">Whether the Swiss imparity principle is enforced.</param>
/// <param name="UnrealisedGainTreatment">The treatment of the unrealised exchange gains.</param>
public sealed record LedgerSettingsDto(
    IReadOnlyDictionary<string, PostingAccountDto> PostingAccounts,
    bool ManualJournalApprovalRequired,
    string? ManualJournalApprovalThreshold,
    Guid? FxUnrealisedGainProvisionAccountId,
    bool EnforceSwissImparityPrinciple,
    string UnrealisedGainTreatment);
