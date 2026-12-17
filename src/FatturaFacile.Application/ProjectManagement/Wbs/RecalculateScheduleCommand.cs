// <copyright file="RecalculateScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Renumbers the WBS and recomputes schedule and roll-up.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record RecalculateScheduleCommand(Guid ProjectId) : ICommand<WbsScheduleSummaryDto>, ITransactionalRequest;
