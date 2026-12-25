// <copyright file="RecipientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>A payee of commissions, royalties or special compensations.</summary>
public sealed record RecipientDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the linked contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the name.</summary>
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>Gets the regime.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the currency of the regime.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the Codice Fiscale.</summary>
    public string? TaxCode { get; init; }

    /// <summary>Gets the VAT number.</summary>
    public string? VatNumber { get; init; }

    /// <summary>Gets the AVS number.</summary>
    public string? AvsNumber { get; init; }

    /// <summary>Gets the birth date.</summary>
    public DateOnly? BirthDate { get; init; }

    /// <summary>Gets the country of residence.</summary>
    public string? CountryOfResidence { get; init; }

    /// <summary>Gets the canton.</summary>
    public string? Canton { get; init; }

    /// <summary>Gets the Enasarco mandate.</summary>
    public string? EnasarcoMandate { get; init; }

    /// <summary>Gets a value indicating whether FIRR accrues.</summary>
    public bool FirrEnabled { get; init; }

    /// <summary>Gets a value indicating whether the work is cultural.</summary>
    public bool IsCulturalSector { get; init; }

    /// <summary>Gets the activity.</summary>
    public string? ActivityType { get; init; }

    /// <summary>Gets the CU causal, the regime default when not set.</summary>
    public string? CuCausal { get; init; }

    /// <summary>Gets the income certified from other clients.</summary>
    public decimal ThirdPartyYtdIncome { get; init; }

    /// <summary>Gets the year of the certified income.</summary>
    public int? ThirdPartyIncomeYear { get; init; }

    /// <summary>Gets the day of the certification.</summary>
    public DateOnly? ThirdPartyDeclaredOn { get; init; }

    /// <summary>Gets a value indicating whether the recipient can be paid.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the declarations, only in the detail.</summary>
    public IReadOnlyList<RecipientCertificateDto>? Certificates { get; init; }

    /// <summary>Gets the INL communications, only in the detail.</summary>
    public IReadOnlyList<RecipientInlNotificationDto>? InlNotifications { get; init; }
}
