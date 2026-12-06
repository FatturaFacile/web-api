// <copyright file="DataRetentionRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The retention rule of the data of one module (table "privacy_retention_rules"). The rules of the modules under a
/// statutory retention duty are locked: law, not the tenant, fixes their period and action.
/// </summary>
public sealed class DataRetentionRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum retention period, in days (100 years).
    /// </summary>
    public const int MaxRetentionDays = 36_500;

    /// <summary>
    /// The maximum length of the legal basis note.
    /// </summary>
    public const int NoteMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataRetentionRule"/> class, enabled.
    /// </summary>
    /// <param name="moduleCode">The module code ("MOD_034_LEADS").</param>
    /// <param name="entityClass">The stored entity the rule applies to (a table name).</param>
    /// <param name="retentionDays">The retention period, in days.</param>
    /// <param name="actionOnExpiry">What happens at expiry, a <see cref="RetentionExpiryActions"/> value.</param>
    /// <param name="isStatutoryLocked">Whether law fixes the period and action.</param>
    /// <param name="legalBasisNote">The legal basis note.</param>
    public DataRetentionRule(string moduleCode, string entityClass, int retentionDays, string actionOnExpiry, bool isStatutoryLocked, string? legalBasisNote)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(entityClass);
        ArgumentOutOfRangeException.ThrowIfLessThan(retentionDays, 1);
        ModuleCode = moduleCode;
        EntityClass = entityClass;
        RetentionDays = retentionDays;
        ActionOnExpiry = RequireAction(actionOnExpiry);
        IsStatutoryLocked = isStatutoryLocked;
        LegalBasisNote = string.IsNullOrWhiteSpace(legalBasisNote) ? null : legalBasisNote.Trim();
        IsEnabled = true;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the module code, unique within the tenant.
    /// </summary>
    public string ModuleCode { get; }

    /// <summary>
    /// Gets the stored entity the rule applies to.
    /// </summary>
    public string EntityClass { get; }

    /// <summary>
    /// Gets the retention period, in days.
    /// </summary>
    public int RetentionDays { get; private set; }

    /// <summary>
    /// Gets what happens at expiry, a <see cref="RetentionExpiryActions"/> value.
    /// </summary>
    public string ActionOnExpiry { get; private set; }

    /// <summary>
    /// Gets a value indicating whether law fixes the period and action.
    /// </summary>
    public bool IsStatutoryLocked { get; }

    /// <summary>
    /// Gets the legal basis note.
    /// </summary>
    public string? LegalBasisNote { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the rule is applied by the purge.
    /// </summary>
    public bool IsEnabled { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the retention period; refused for a statutory locked rule.
    /// </summary>
    /// <param name="days">The days, between 1 and <see cref="MaxRetentionDays"/>.</param>
    public void ChangeRetentionDays(int days)
    {
        EnsureUnlocked();
        ArgumentOutOfRangeException.ThrowIfLessThan(days, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(days, MaxRetentionDays);
        RetentionDays = days;
    }

    /// <summary>
    /// Changes the action at expiry; refused for a statutory locked rule.
    /// </summary>
    /// <param name="action">A <see cref="RetentionExpiryActions"/> value.</param>
    public void ChangeAction(string action)
    {
        EnsureUnlocked();
        ActionOnExpiry = RequireAction(action);
    }

    /// <summary>
    /// Enables or disables the rule.
    /// </summary>
    /// <param name="enabled">The new state.</param>
    public void SetEnabled(bool enabled) => IsEnabled = enabled;

    /// <summary>
    /// Sets the legal basis note.
    /// </summary>
    /// <param name="note">The note, or <see langword="null"/> to clear it.</param>
    public void SetLegalBasisNote(string? note) => LegalBasisNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

    private static string RequireAction(string action) =>
        RetentionExpiryActions.IsValid(action) ? action : throw new ArgumentException("Unknown action '" + action + "'.", nameof(action));

    private void EnsureUnlocked()
    {
        if (IsStatutoryLocked)
        {
            throw new BusinessRuleViolationException("retention_rule_locked", "The retention of a statutory locked module is fixed by law and cannot be changed.");
        }
    }
}
