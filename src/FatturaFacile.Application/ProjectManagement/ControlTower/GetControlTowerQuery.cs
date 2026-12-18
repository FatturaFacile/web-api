// <copyright file="GetControlTowerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Reads the control tower of a project.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetControlTowerQuery(Guid ProjectId) : IQuery<ControlTowerDto>;
