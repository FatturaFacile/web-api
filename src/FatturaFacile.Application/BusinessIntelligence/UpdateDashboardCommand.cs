// <copyright file="UpdateDashboardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Changes the properties of a dashboard the client sent.</summary>
/// <param name="Id">The dashboard.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Visibility">private or company.</param>
/// <param name="Filters">The period and dimension filters.</param>
public sealed record UpdateDashboardCommand(
    Guid Id,
    Optional<string?> Name,
    Optional<string?> Description,
    Optional<string?> Visibility,
    Optional<JsonElement?> Filters)
    : ICommand<DashboardDto>, ITransactionalRequest;
