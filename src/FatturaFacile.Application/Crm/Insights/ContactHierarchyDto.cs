// <copyright file="ContactHierarchyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// The place of a contact in its group: the chain of ancestors and the tree of its descendants.
/// </summary>
/// <param name="Ancestors">The ancestors, from the root down to the parent of the contact.</param>
/// <param name="Tree">The contact with its descendants.</param>
public sealed record ContactHierarchyDto(IReadOnlyList<ContactSummaryDto> Ancestors, ContactTreeNodeDto Tree);
