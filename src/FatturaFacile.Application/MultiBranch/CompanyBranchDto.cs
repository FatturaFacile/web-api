// <copyright file="CompanyBranchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A branch or local unit with its registry data.</summary>
public sealed record CompanyBranchDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string BranchCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the branch type code.</summary>
    public string BranchType { get; init; } = string.Empty;

    /// <summary>Gets the BUR / REE number.</summary>
    public string? BurReeEstablishmentId { get; init; }

    /// <summary>Gets the ZEFIX UID.</summary>
    public string? ZefixBranchUid { get; init; }

    /// <summary>Gets the canton.</summary>
    public string? CantonCode { get; init; }

    /// <summary>Gets the language of the documents.</summary>
    public string DefaultLanguage { get; init; } = string.Empty;

    /// <summary>Gets the QR-IBAN.</summary>
    public string? QrIban { get; init; }

    /// <summary>Gets the bank account of the QR-IBAN.</summary>
    public Guid? BankAccountId { get; init; }

    /// <summary>Gets the REA province.</summary>
    public string? ReaOfficeProvince { get; init; }

    /// <summary>Gets the REA local unit number.</summary>
    public string? ReaLocalUnitNumber { get; init; }

    /// <summary>Gets the separate VAT activity.</summary>
    public Guid? SeparateVatActivityArt36Id { get; init; }

    /// <summary>Gets the code of the separate VAT activity.</summary>
    public string? SeparateVatActivityCode { get; init; }

    /// <summary>Gets the default warehouse.</summary>
    public Guid? DefaultWarehouseId { get; init; }

    /// <summary>Gets the default bank account.</summary>
    public Guid? DefaultBankAccountId { get; init; }

    /// <summary>Gets the default geographic price list.</summary>
    public Guid? DefaultGeoPriceListId { get; init; }

    /// <summary>Gets the street.</summary>
    public string? AddressStreet { get; init; }

    /// <summary>Gets the city.</summary>
    public string? AddressCity { get; init; }

    /// <summary>Gets the postal code.</summary>
    public string? AddressPostalCode { get; init; }

    /// <summary>Gets the country.</summary>
    public string AddressCountry { get; init; } = string.Empty;

    /// <summary>Gets the header HTML.</summary>
    public string? LetterheadHeaderHtml { get; init; }

    /// <summary>Gets the footer HTML.</summary>
    public string? LetterheadFooterHtml { get; init; }

    /// <summary>Gets the logo media.</summary>
    public Guid? LogoMediaId { get; init; }

    /// <summary>Gets a value indicating whether the branch is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether the branch is the headquarters.</summary>
    public bool IsHeadquarters { get; init; }

    /// <summary>Gets when the branch was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
