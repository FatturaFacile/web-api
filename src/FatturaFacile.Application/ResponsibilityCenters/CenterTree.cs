// <copyright file="CenterTree.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.ResponsibilityCenters;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Adapts the centers to the shared hierarchy walks of <see cref="CenterHierarchy"/>.</summary>
public static class CenterTree
{
    /// <summary>Gets the nodes by identifier.</summary>
    /// <param name="centers">The centers.</param>
    /// <returns>The nodes.</returns>
    public static IReadOnlyDictionary<Guid, HierarchyNode> Nodes(IEnumerable<ResponsibilityCenter> centers) =>
        centers.ToDictionary(c => c.Id, c => new HierarchyNode(c.ParentId, c.CenterType, c.ValidFrom, c.ValidTo));
}
