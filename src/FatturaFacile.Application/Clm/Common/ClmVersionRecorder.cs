// <copyright file="ClmVersionRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// Records the version snapshots of a contract (Laravel "ClmDmsBridgeService::recordVersionSnapshot"): the terms and the
/// clauses as they are stored, sealed with a SHA-256 hash. The document of the document management system is not created.
/// </summary>
/// <param name="clauses">The contract clauses.</param>
/// <param name="versions">The versions.</param>
public sealed class ClmVersionRecorder(IRepository<ClmContractClause> clauses, IRepository<ClmContractVersion> versions)
{
    /// <summary>
    /// Adds the next version of a contract. The clauses are read from the store, so they have to be saved first; the caller
    /// saves the version.
    /// </summary>
    /// <param name="contract">The tracked contract; its current version number moves on.</param>
    /// <param name="changeSummary">What changed.</param>
    /// <param name="diff">The changes (serialized as JSON), or null.</param>
    /// <param name="documentFileId">The document file, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new version.</returns>
    public Task<ClmContractVersion> RecordAsync(ClmContractAgreement contract, string changeSummary, object? diff, Guid? documentFileId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return RecordCoreAsync(contract, changeSummary, diff, documentFileId, cancellationToken);
    }

    private static string Hash(string snapshot) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(snapshot)));

    private static string? Date(DateOnly? day) => day?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Snapshot(ClmContractAgreement contract, IReadOnlyList<ClmContractClause> rows) =>
        ClmJson.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["contract_number"] = contract.ContractNumber,
            ["title"] = contract.Title,
            ["status"] = contract.Status,
            ["effective_date"] = Date(contract.EffectiveDate),
            ["initial_end_date"] = Date(contract.InitialEndDate),
            ["renewal_type"] = contract.RenewalType,
            ["renewal_term_months"] = contract.RenewalTermMonths,
            ["termination_notice_days"] = contract.TerminationNoticeDays,
            ["last_valid_cancellation_date"] = Date(contract.LastValidCancellationDate),
            ["total_contract_value"] = contract.TotalContractValue.ToString("0.0000", CultureInfo.InvariantCulture),
            ["currency"] = contract.Currency,
            ["indexation_rule"] = contract.IndexationRule,
            ["requires_double_signature_art_1341"] = contract.RequiresDoubleSignatureArt1341,
            ["clauses"] = rows.Select(c => new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["code"] = c.ClauseCode,
                ["title"] = c.Title,
                ["is_onerous_art_1341"] = c.IsOnerousArt1341,
                ["clause_version"] = c.ClauseVersion,
            }).ToList(),
        });

    private async Task<ClmContractVersion> RecordCoreAsync(ClmContractAgreement contract, string changeSummary, object? diff, Guid? documentFileId, CancellationToken cancellationToken)
    {
        var rows = (await clauses.ListAsync(c => c.ContractId == contract.Id, cancellationToken).ConfigureAwait(false)).OrderBy(c => c.SortOrder).ToList();
        var snapshot = Snapshot(contract, rows);
        var number = (await versions.ListAsync(v => v.ContractId == contract.Id, cancellationToken).ConfigureAwait(false)).Select(v => v.VersionNumber).DefaultIfEmpty(0).Max() + 1;
        var version = new ClmContractVersion(contract.Id, number, changeSummary, Hash(snapshot), snapshot);
        version.Attach(diff is null ? null : ClmJson.Serialize(diff), documentFileId);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        contract.RecordVersion(number);
        return version;
    }
}
