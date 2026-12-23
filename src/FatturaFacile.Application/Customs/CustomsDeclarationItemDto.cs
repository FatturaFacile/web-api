// <copyright file="CustomsDeclarationItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>A goods line of a declaration.</summary>
public sealed class CustomsDeclarationItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position of the line.</summary>
    public int LineNumber { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the identifier of the article at the trader.</summary>
    public string? TraderItemId { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the tariff number.</summary>
    public string CommodityCode { get; init; } = string.Empty;

    /// <summary>Gets the statistical key.</summary>
    public int? StatisticalCode { get; init; }

    /// <summary>Gets the gross mass.</summary>
    public decimal GrossMass { get; init; }

    /// <summary>Gets the net mass.</summary>
    public decimal NetMass { get; init; }

    /// <summary>Gets the quantity in the additional unit.</summary>
    public decimal? AdditionalUnit { get; init; }

    /// <summary>Gets the permit obligation code.</summary>
    public int? PermitObligation { get; init; }

    /// <summary>Gets the non customs law obligation code.</summary>
    public int? NonCustomsLawObligation { get; init; }

    /// <summary>Gets a value indicating whether the goods are a repair.</summary>
    public bool IsRepair { get; init; }

    /// <summary>Gets the clearance type code.</summary>
    public int? CustomsClearanceType { get; init; }

    /// <summary>Gets whether the goods are commercial.</summary>
    public int? CommercialGood { get; init; }

    /// <summary>Gets the statistical value.</summary>
    public decimal StatisticalValue { get; init; }

    /// <summary>Gets the value for VAT.</summary>
    public decimal? VatValue { get; init; }

    /// <summary>Gets the VAT code.</summary>
    public int? VatCode { get; init; }

    /// <summary>Gets the duty rate.</summary>
    public decimal? DutyRate { get; init; }

    /// <summary>Gets the country of origin.</summary>
    public string? OriginCountry { get; init; }

    /// <summary>Gets a value indicating whether preferential origin is claimed.</summary>
    public bool Preference { get; init; }

    /// <summary>Gets the packaging type.</summary>
    public string? PackagingType { get; init; }

    /// <summary>Gets the number of packages.</summary>
    public int PackageQuantity { get; init; }

    /// <summary>Gets the marks of the packages.</summary>
    public string? PackagingReference { get; init; }

    /// <summary>Gets the produced documents.</summary>
    public IReadOnlyList<CustomsProducedDocument> ProducedDocuments { get; init; } = [];
}
