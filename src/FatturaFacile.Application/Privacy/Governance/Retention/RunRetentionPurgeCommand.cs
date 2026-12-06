// <copyright file="RunRetentionPurgeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Runs the retention purge of the tenant ("POST /api/v1/privacy/retention-rules/run-now").
/// </summary>
/// <param name="DryRun">Whether to only count what would be purged.</param>
public sealed record RunRetentionPurgeCommand(bool DryRun) : ICommand<RetentionRunLogDto>, ITransactionalRequest;
