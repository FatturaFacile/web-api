// <copyright file="ItalianVatSection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// A sectional of a VAT register (sezionale, Laravel "VatSection", table "it_vat_sections"). Every sectional numbers its lines
/// progressively within the calendar year; the register, code and document kind never change.
/// </summary>
/// <param name="registerType">The register.</param>
/// <param name="code">The code, stored upper-case.</param>
/// <param name="documentKind">The default document kind.</param>
public sealed class ItalianVatSection(string registerType, string code, string? documentKind) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the register type and document kind.</summary>
    public const int TypeMaxLength = 20;

    /// <summary>The maximum length of the code.</summary>
    public const int CodeMaxLength = 20;

    /// <summary>The maximum length of the name.</summary>
    public const int NameMaxLength = 120;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the register.</summary>
    public string RegisterType { get; } = ItalianVatVocabulary.RegisterTypes.Contains(registerType, StringComparer.Ordinal)
        ? registerType
        : throw new ArgumentException("The register type is not supported.", nameof(registerType));

    /// <summary>Gets the code.</summary>
    public string Code { get; } = CatalogText.Required(code, CodeMaxLength, nameof(code)).ToUpperInvariant();

    /// <summary>Gets the default document kind.</summary>
    public string? DocumentKind { get; } = documentKind is null || ItalianVatVocabulary.DocumentKinds.Contains(documentKind, StringComparer.Ordinal)
        ? documentKind
        : throw new ArgumentException("The document kind is not supported.", nameof(documentKind));

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Gets a value indicating whether lines can be recorded in the sectional.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Gets a value indicating whether the sectional belongs to the register of third-party goods.</summary>
    public bool IsGoodsRegister => string.Equals(RegisterType, ItalianVatVocabulary.ThirdPartyGoods, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the name and the active flag, the only settings that can change after the sectional is created.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="isActive">Whether lines can be recorded.</param>
    public void Revise(string name, bool isActive)
    {
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        IsActive = isActive;
    }
}
