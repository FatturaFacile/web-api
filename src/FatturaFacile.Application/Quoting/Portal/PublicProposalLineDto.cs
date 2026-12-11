// <copyright file="PublicProposalLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// A line of the public proposal.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="SectionId">The section.</param>
/// <param name="LineType">The type of the line.</param>
/// <param name="SelectionMode">Whether the line is mandatory, optional or one of a group of alternatives.</param>
/// <param name="AlternativeGroup">The group of alternatives.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Description">The description.</param>
/// <param name="LongDescription">The long description.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price, after the volume tiers.</param>
/// <param name="TaxRate">The tax rate in percent.</param>
/// <param name="Selected">Whether the line is in the offer.</param>
/// <param name="Net">The net amount of the line, zero when it is not in the offer.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The DTO mirrors the fields of a public proposal line.")]
public sealed record PublicProposalLineDto(
    Guid Id,
    Guid? SectionId,
    string LineType,
    string SelectionMode,
    string? AlternativeGroup,
    string? Sku,
    string Description,
    string? LongDescription,
    string? Uom,
    string Quantity,
    string UnitPrice,
    string TaxRate,
    bool Selected,
    string Net);
