// <copyright file="RunPrivacyRetentionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Runs the active retention policies, or the one of a table ("POST /api/v1/settings/privacy/retention-runs").
/// </summary>
/// <param name="DryRun">Whether the rows are only counted, <see langword="true"/> when <see langword="null"/>.</param>
/// <param name="EntryKey">Only the policy of this table.</param>
public sealed record RunPrivacyRetentionCommand(bool? DryRun, string? EntryKey) : ICommand<IReadOnlyList<PrivacyRetentionRunDto>>, ITransactionalRequest;
