// <copyright file="EightDPreventionItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>A prevention measure listed in D7.</summary>
/// <param name="Type">The kind of measure.</param>
/// <param name="Description">What is done.</param>
/// <param name="Done">Whether it is done.</param>
public sealed record EightDPreventionItem(string? Type, string? Description, bool? Done);
