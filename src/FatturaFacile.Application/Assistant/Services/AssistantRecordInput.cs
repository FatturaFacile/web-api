// <copyright file="AssistantRecordInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Assistant;

namespace FatturaFacile.Application.Assistant.Services;

/// <summary>
/// Input payload for persisting an assistant question outcome.
/// </summary>
/// <param name="UserId">The caller user identifier.</param>
/// <param name="TenantId">The active tenant identifier.</param>
/// <param name="ExistingThread">The existing thread, or <see langword="null"/> to create one.</param>
/// <param name="Question">The natural-language question.</param>
/// <param name="ResolverName">The resolver name.</param>
/// <param name="Outcome">The outcome.</param>
/// <param name="Query">The matched query, if any.</param>
/// <param name="Parameters">The validated integer parameters.</param>
/// <param name="Rows">The result rows.</param>
public sealed record AssistantRecordInput(
    Guid UserId,
    Guid TenantId,
    AssistantThread? ExistingThread,
    string Question,
    string ResolverName,
    string Outcome,
    ICatalogueQuery? Query,
    IReadOnlyDictionary<string, int> Parameters,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows);
