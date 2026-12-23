// <copyright file="CustomsSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>The customs setup of the company.</summary>
public sealed class CustomsSettingsDto
{
    /// <summary>Gets the identifier, or <see langword="null"/> while nothing was saved.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether assessment decisions are retrieved daily.</summary>
    public bool AutoRetrieve { get; init; }

    /// <summary>Gets the trader identification number.</summary>
    public string? TraderIdentificationNumber { get; init; }

    /// <summary>Gets the declarant number.</summary>
    public int? DeclarantNumber { get; init; }

    /// <summary>Gets the declarant name.</summary>
    public string? DeclarantName { get; init; }

    /// <summary>Gets the declarant street.</summary>
    public string? DeclarantStreet { get; init; }

    /// <summary>Gets the declarant postal code.</summary>
    public string? DeclarantPostalCode { get; init; }

    /// <summary>Gets the declarant city.</summary>
    public string? DeclarantCity { get; init; }

    /// <summary>Gets the declarant country.</summary>
    public string? DeclarantCountry { get; init; }

    /// <summary>Gets the customs account.</summary>
    public string? CustomsAccount { get; init; }

    /// <summary>Gets the VAT account at customs.</summary>
    public string? VatAccount { get; init; }

    /// <summary>Gets the VAT number.</summary>
    public string? VatNumber { get; init; }

    /// <summary>Gets the receipt role.</summary>
    public int? ReceiptRole { get; init; }

    /// <summary>Gets the duty expense account.</summary>
    public Guid? DutyExpenseAccountId { get; init; }

    /// <summary>Gets the customs payable account.</summary>
    public Guid? CustomsPayableAccountId { get; init; }

    /// <summary>Gets the import VAT account.</summary>
    public Guid? ImportVatAccountId { get; init; }
}
