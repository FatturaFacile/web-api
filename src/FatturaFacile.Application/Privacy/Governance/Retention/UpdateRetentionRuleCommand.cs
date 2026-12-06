// <copyright file="UpdateRetentionRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Changes a retention rule ("PUT /api/v1/privacy/retention-rules/{id}"); a null period, action or flag is ignored (Laravel
/// "sometimes"), a null note clears the note. The period and action of a statutory locked rule cannot be changed.
/// </summary>
public sealed record UpdateRetentionRuleCommand : ICommand<DataRetentionRuleDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the rule identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the retention period, in days.
    /// </summary>
    public Optional<int?> RetentionDays { get; init; }

    /// <summary>
    /// Gets the action at expiry.
    /// </summary>
    public Optional<string?> ActionOnExpiry { get; init; }

    /// <summary>
    /// Gets a value indicating whether the purge applies the rule.
    /// </summary>
    public Optional<bool?> IsEnabled { get; init; }

    /// <summary>
    /// Gets the legal basis note.
    /// </summary>
    public Optional<string?> LegalBasisNote { get; init; }
}
