// <copyright file="ContactTreeNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// A node of the descendant tree of a contact.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="DisplayName">The company name, else the full name of the person.</param>
/// <param name="Type">The relationship type.</param>
/// <param name="Country">The country code.</param>
/// <param name="ParentId">The parent contact.</param>
/// <param name="HierarchyType">The kind of link to the parent.</param>
/// <param name="Children">The child contacts.</param>
public sealed record ContactTreeNodeDto(
    Guid Id,
    string DisplayName,
    string Type,
    string Country,
    Guid? ParentId,
    string? HierarchyType,
    IReadOnlyList<ContactTreeNodeDto> Children);
