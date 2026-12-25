// <copyright file="RecipientProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>A payee of commissions, royalties or special compensations ("fiscal_recipient_profiles").</summary>
public sealed class RecipientProfile : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the linked contact.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Gets or sets the regime, see <see cref="RecipientRegimes"/>.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the jurisdiction.</summary>
    public string Jurisdiction { get; set; } = string.Empty;

    /// <summary>Gets or sets the Codice Fiscale.</summary>
    public string? TaxCode { get; set; }

    /// <summary>Gets or sets the VAT number.</summary>
    public string? VatNumber { get; set; }

    /// <summary>Gets or sets the AVS number.</summary>
    public string? AvsNumber { get; set; }

    /// <summary>Gets or sets the birth date.</summary>
    public DateOnly? BirthDate { get; set; }

    /// <summary>Gets or sets the country of residence.</summary>
    public string? CountryOfResidence { get; set; }

    /// <summary>Gets or sets the canton.</summary>
    public string? Canton { get; set; }

    /// <summary>Gets or sets the Enasarco mandate.</summary>
    public string? EnasarcoMandate { get; set; }

    /// <summary>Gets or sets a value indicating whether FIRR accrues.</summary>
    public bool FirrEnabled { get; set; }

    /// <summary>Gets or sets a value indicating whether the work is cultural or artistic.</summary>
    public bool IsCulturalSector { get; set; }

    /// <summary>Gets or sets the activity of a foreign performer.</summary>
    public string? ActivityType { get; set; }

    /// <summary>Gets or sets the CU causal that overrides the regime default.</summary>
    public string? CuCausal { get; set; }

    /// <summary>Gets or sets the income certified from other clients.</summary>
    public decimal ThirdPartyYtdIncome { get; set; }

    /// <summary>Gets or sets the year of the certified income.</summary>
    public int? ThirdPartyIncomeYear { get; set; }

    /// <summary>Gets or sets the day of the certification.</summary>
    public DateOnly? ThirdPartyDeclaredOn { get; set; }

    /// <summary>Gets or sets a value indicating whether the recipient can be paid.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the moment of the last posted payment; writing it serialises concurrent postings.</summary>
    public DateTime? LastPostedAt { get; set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
