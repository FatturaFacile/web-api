// <copyright file="WipSkipped.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>A project a batch could not value, with the reason.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Reason">The reason.</param>
public sealed record WipSkipped(Guid ProjectId, string Reason);
