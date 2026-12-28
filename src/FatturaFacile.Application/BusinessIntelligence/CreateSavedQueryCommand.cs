// <copyright file="CreateSavedQueryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Saves a query.</summary>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Dataset">The dataset key.</param>
/// <param name="Spec">The specification.</param>
/// <param name="CalculatedMeasures">The keys of the calculated measures.</param>
/// <param name="Pivot">The pivot layout.</param>
/// <param name="Visibility">private or company.</param>
/// <param name="SnapshotFrequency">daily, weekly, monthly or none.</param>
public sealed record CreateSavedQueryCommand(
    string? Name,
    string? Description,
    string? Dataset,
    JsonElement? Spec,
    IReadOnlyList<string>? CalculatedMeasures,
    JsonElement? Pivot,
    string? Visibility,
    string? SnapshotFrequency)
    : ICommand<SavedQueryDto>, ITransactionalRequest;
