// <copyright file="ReleaseMpsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>Freezes the buckets with a confirmed receipt and hands the receipts to MRP.</summary>
/// <param name="HorizonId">The horizon.</param>
/// <param name="ScheduleIds">The schedules, all when null or empty.</param>
/// <param name="AcknowledgeWarnings">Whether negative balances and overloads are accepted.</param>
public sealed record ReleaseMpsCommand(Guid HorizonId, IReadOnlyList<string>? ScheduleIds, bool AcknowledgeWarnings) : ICommand<MpsReleaseResultDto>, ITransactionalRequest;
