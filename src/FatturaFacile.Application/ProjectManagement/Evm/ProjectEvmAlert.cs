// <copyright file="ProjectEvmAlert.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>An earned value threshold alert handed to the notification channel.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="ProjectNumber">The number of the project.</param>
/// <param name="WbsNodeId">The task (WBS node), or none for the project.</param>
/// <param name="WbsLabel">The label of the node.</param>
/// <param name="Metric">The metric: cpi, spi or absorption.</param>
/// <param name="Value">The value that breaches.</param>
/// <param name="Threshold">The threshold.</param>
/// <param name="Severity">The severity: warning or critical.</param>
public sealed record ProjectEvmAlert(Guid ProjectId, string ProjectNumber, Guid? WbsNodeId, string? WbsLabel, string Metric, decimal Value, decimal Threshold, string Severity);
