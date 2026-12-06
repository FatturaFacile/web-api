// <copyright file="PrivacyRetentionPolicyWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Creates or updates the retention policy of a table (Laravel "PrivacyRetentionService::savePolicy"): only tables the register
/// lets age out can have a policy, accounting, payroll and evidence records are refused because their retention is fixed by law.
/// </summary>
/// <param name="policies">The policy repository.</param>
public sealed class PrivacyRetentionPolicyWriter(IRepository<PrivacyRetentionPolicy> policies)
{
    /// <summary>
    /// The error key of an unusable table.
    /// </summary>
    public const string EntryKeyField = "entry_key";

    /// <summary>
    /// Creates or updates a policy; the caller saves it.
    /// </summary>
    /// <param name="entryKey">The key of the registered table.</param>
    /// <param name="retentionDays">The days after which a row is anonymised.</param>
    /// <param name="isActive">Whether the policy runs.</param>
    /// <param name="legalBasisNote">The legal basis note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    /// <exception cref="RequestValidationException">The table is unknown or cannot have a policy.</exception>
    public Task<PrivacyRetentionPolicy> SaveAsync(string entryKey, int retentionDays, bool isActive, string? legalBasisNote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entryKey);
        return SaveCoreAsync(entryKey, retentionDays, isActive, legalBasisNote, cancellationToken);
    }

    private async Task<PrivacyRetentionPolicy> SaveCoreAsync(string entryKey, int retentionDays, bool isActive, string? legalBasisNote, CancellationToken cancellationToken)
    {
        var entry = PersonalDataRegistry.Find(entryKey)
            ?? throw RequestValidationException.ForField(EntryKeyField, $"Unknown personal data registry entry [{entryKey}].");
        if (!entry.SupportsRetentionPolicy)
        {
            throw RequestValidationException.ForField(EntryKeyField, $"The table [{entryKey}] cannot have a retention policy: its retention is fixed by law or it cannot be aged out ({PersonalDataRetentionCodes.ToCode(entry.Retention)}).");
        }

        var policy = (await policies.ListAsync(p => p.EntryKey == entryKey, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = policy is null;
        policy ??= new PrivacyRetentionPolicy(entryKey);
        try
        {
            policy.Configure(retentionDays, isActive, legalBasisNote);
        }
        catch (PrivacyWorkflowException exception)
        {
            throw RequestValidationException.ForField(EntryKeyField, exception.Message);
        }

        if (isNew)
        {
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(policy);
        }

        return policy;
    }
}
