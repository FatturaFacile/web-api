// <copyright file="UpdateSavedQueryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Changes a saved query; only the sent fields change.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Dataset">The dataset key.</param>
/// <param name="Spec">The specification.</param>
/// <param name="CalculatedMeasures">The keys of the calculated measures.</param>
/// <param name="Pivot">The pivot layout.</param>
/// <param name="Visibility">private or company.</param>
/// <param name="SnapshotFrequency">daily, weekly, monthly or none.</param>
public sealed record UpdateSavedQueryCommand(
    Guid Id,
    Optional<string?> Name,
    Optional<string?> Description,
    Optional<string?> Dataset,
    Optional<JsonElement?> Spec,
    Optional<IReadOnlyList<string>?> CalculatedMeasures,
    Optional<JsonElement?> Pivot,
    Optional<string?> Visibility,
    Optional<string?> SnapshotFrequency)
    : ICommand<SavedQueryDto>, ITransactionalRequest;
