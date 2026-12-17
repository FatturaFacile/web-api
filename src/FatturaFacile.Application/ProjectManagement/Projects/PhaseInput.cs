// <copyright file="PhaseInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>A phase sent when a project is opened.</summary>
/// <param name="Name">The name.</param>
/// <param name="SequenceOrder">The position; the order of the list when absent.</param>
/// <param name="PlannedStartDate">The planned start; the one of the project when absent.</param>
/// <param name="PlannedEndDate">The planned end; the one of the project when absent.</param>
public sealed record PhaseInput(string? Name, int? SequenceOrder, DateOnly? PlannedStartDate, DateOnly? PlannedEndDate);
