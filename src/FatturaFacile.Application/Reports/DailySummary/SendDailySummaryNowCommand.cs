// <copyright file="SendDailySummaryNowCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Queues the ERP daily summary for the signed-in user, or for another member of the company when the caller administers it.
/// </summary>
/// <param name="UserId">The member the report is for, or null for the caller.</param>
public sealed record SendDailySummaryNowCommand(Guid? UserId) : ICommand<ReportQueuedDto>, ITransactionalRequest;
