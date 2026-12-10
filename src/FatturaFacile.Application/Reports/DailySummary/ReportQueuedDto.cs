// <copyright file="ReportQueuedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// The answer to a request to send a report now.
/// </summary>
/// <param name="Queued">Always true: the report was queued.</param>
/// <param name="RecipientEmail">The address the report goes to.</param>
/// <param name="IsTest">Whether it is a test report.</param>
public sealed record ReportQueuedDto(bool Queued, string RecipientEmail, bool IsTest);
