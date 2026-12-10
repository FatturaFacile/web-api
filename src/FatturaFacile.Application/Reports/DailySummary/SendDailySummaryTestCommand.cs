// <copyright file="SendDailySummaryTestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Queues a test ERP daily summary for the signed-in user; at most five test reports can be requested every five minutes.
/// </summary>
public sealed record SendDailySummaryTestCommand : ICommand<ReportQueuedDto>, ITransactionalRequest;
