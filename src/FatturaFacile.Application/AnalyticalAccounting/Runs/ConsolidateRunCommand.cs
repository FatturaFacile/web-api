// <copyright file="ConsolidateRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>
/// Consolidates a preview run: the cycle is recomputed on the current ledger, stored in place and posted as one STEP_DOWN_APPORTIONMENT
/// entry per allocation; the period is then locked against manual adjustments and a second run of the schedule.
/// </summary>
/// <param name="Id">The preview run.</param>
public sealed record ConsolidateRunCommand(Guid Id) : ICommand<RunDto>, ITransactionalRequest;
