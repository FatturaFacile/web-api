// <copyright file="CustomsDeclarationItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A goods line of a <see cref="CustomsDeclaration"/> ("customs_declaration_items").</summary>
public sealed class CustomsDeclarationItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the declaration.</summary>
    public Guid DeclarationId { get; set; }

    /// <summary>Gets or sets the position of the line, from 1.</summary>
    public int LineNumber { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the identifier of the article at the trader.</summary>
    public string? TraderItemId { get; set; }

    /// <summary>Gets or sets the description of the goods.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the tariff number.</summary>
    public string CommodityCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the statistical key.</summary>
    public int? StatisticalCode { get; set; }

    /// <summary>Gets or sets the gross mass in kilograms.</summary>
    public decimal GrossMass { get; set; }

    /// <summary>Gets or sets the net mass in kilograms.</summary>
    public decimal NetMass { get; set; }

    /// <summary>Gets or sets the quantity in the additional unit.</summary>
    public decimal? AdditionalUnit { get; set; }

    /// <summary>Gets or sets the permit obligation code.</summary>
    public int? PermitObligation { get; set; }

    /// <summary>Gets or sets the non customs law obligation code.</summary>
    public int? NonCustomsLawObligation { get; set; }

    /// <summary>Gets or sets a value indicating whether the goods are a repair.</summary>
    public bool IsRepair { get; set; }

    /// <summary>Gets or sets the clearance type code.</summary>
    public int? CustomsClearanceType { get; set; }

    /// <summary>Gets or sets whether the goods are commercial (1 or 2).</summary>
    public int? CommercialGood { get; set; }

    /// <summary>Gets or sets the statistical value.</summary>
    public decimal StatisticalValue { get; set; }

    /// <summary>Gets or sets the value for VAT.</summary>
    public decimal? VatValue { get; set; }

    /// <summary>Gets or sets the VAT code.</summary>
    public int? VatCode { get; set; }

    /// <summary>Gets or sets the duty rate.</summary>
    public decimal? DutyRate { get; set; }

    /// <summary>Gets or sets the country of origin.</summary>
    public string? OriginCountry { get; set; }

    /// <summary>Gets or sets a value indicating whether preferential origin is claimed.</summary>
    public bool Preference { get; set; }

    /// <summary>Gets or sets the packaging type.</summary>
    public string? PackagingType { get; set; }

    /// <summary>Gets or sets the number of packages.</summary>
    public int PackageQuantity { get; set; }

    /// <summary>Gets or sets the marks of the packages.</summary>
    public string? PackagingReference { get; set; }

    /// <summary>Gets or sets the produced documents as a JSON array.</summary>
    public string? ProducedDocuments { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
