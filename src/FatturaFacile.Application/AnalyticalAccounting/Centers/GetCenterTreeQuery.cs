// <copyright file="GetCenterTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Gets the nested tree of centers, optionally limited to the subtree of a root.</summary>
/// <param name="RootId">The root of the subtree as it was sent; a value that is not a known center gives an empty tree.</param>
/// <param name="ActiveOnly">Whether to keep the active centers only.</param>
public sealed record GetCenterTreeQuery(string? RootId, bool ActiveOnly) : IQuery<IReadOnlyList<CenterTreeNodeDto>>;
