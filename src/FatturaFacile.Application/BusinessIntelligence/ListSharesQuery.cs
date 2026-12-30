// <copyright file="ListSharesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The members a dashboard or a saved query is shared with.</summary>
/// <param name="ResourceType">The resource type.</param>
/// <param name="ResourceId">The resource.</param>
public sealed record ListSharesQuery(string? ResourceType, Guid? ResourceId) : IQuery<IReadOnlyList<ShareDto>>;
