// <copyright file="GetRetainerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>Reads the prepaid retainer of a project: its balance and the latest movements.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetRetainerQuery(Guid ProjectId) : IQuery<RetainerDto>;
