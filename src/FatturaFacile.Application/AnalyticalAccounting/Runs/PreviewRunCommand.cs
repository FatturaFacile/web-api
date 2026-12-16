// <copyright file="PreviewRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>
/// Previews the step-down cycle of a schedule for a month: a stored snapshot with the full allocation trace that writes nothing to
/// the ledger and replaces the previous previews of the same schedule and month (Laravel "RunRequest" on "runs.preview").
/// </summary>
public sealed record PreviewRunCommand : ICommand<RunDto>, ITransactionalRequest
{
    /// <summary>Gets the schedule.</summary>
    public Optional<Guid?> ScheduleId { get; init; }

    /// <summary>Gets the month, as "yyyy-MM".</summary>
    public Optional<string?> PeriodKey { get; init; }
}
