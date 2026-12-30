// <copyright file="CreateDashboardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Creates an empty dashboard.</summary>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Visibility">private or company; private when empty.</param>
/// <param name="Filters">The period and dimension filters.</param>
public sealed record CreateDashboardCommand(string? Name, string? Description, string? Visibility, JsonElement? Filters)
    : ICommand<DashboardDto>, ITransactionalRequest;
