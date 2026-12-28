// <copyright file="ListAccountMappingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Lists the account mappings.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record ListAccountMappingsQuery(Guid PerimeterId)
    : IQuery<IReadOnlyList<AccountMappingDto>>;
