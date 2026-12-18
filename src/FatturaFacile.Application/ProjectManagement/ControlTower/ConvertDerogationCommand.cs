// <copyright file="ConvertDerogationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Converts an extra-budget derogation into a change order: the overrun joins the approved variations of the baseline cost line.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="DerogationId">The derogation.</param>
public sealed record ConvertDerogationCommand(Guid ProjectId, Guid DerogationId) : ICommand<DerogationDto>, ITransactionalRequest;
