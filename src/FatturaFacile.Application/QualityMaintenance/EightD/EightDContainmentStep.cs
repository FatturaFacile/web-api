// <copyright file="EightDContainmentStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>A containment step listed in D3.</summary>
/// <param name="Description">What is done.</param>
/// <param name="ResponsibleId">Who does it.</param>
/// <param name="DueDate">By when.</param>
/// <param name="Done">Whether it is done.</param>
public sealed record EightDContainmentStep(string? Description, Guid? ResponsibleId, DateOnly? DueDate, bool? Done);
