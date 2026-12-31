// <copyright file="VarroaTreatment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// A veterinary anti-varroa treatment of an apiary or of some of its hives, with its withdrawal period
/// ("bee_varroa_treatments"). The withdrawal covers the treatment date up to, but excluding, the end date.
/// </summary>
public sealed class VarroaTreatment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the treated apiary.</summary>
    public Guid ApiaryId { get; set; }

    /// <summary>Gets or sets a value indicating whether every hive of the apiary is treated.</summary>
    public bool WholeApiary { get; set; } = true;

    /// <summary>Gets or sets the JSON array of the treated hive identifiers when not the whole apiary.</summary>
    public string? HiveIdsJson { get; set; }

    /// <summary>Gets or sets the treatment date.</summary>
    public DateOnly TreatmentDate { get; set; }

    /// <summary>Gets or sets the date the treatment ended.</summary>
    public DateOnly? TreatmentEndDate { get; set; }

    /// <summary>Gets or sets the veterinary product code.</summary>
    public string Product { get; set; } = string.Empty;

    /// <summary>Gets or sets the active substance.</summary>
    public string ActiveSubstance { get; set; } = string.Empty;

    /// <summary>Gets or sets the commercial name.</summary>
    public string? CommercialName { get; set; }

    /// <summary>Gets or sets the drug batch.</summary>
    public string? DrugBatch { get; set; }

    /// <summary>Gets or sets the veterinary prescription reference.</summary>
    public string? PrescriptionRef { get; set; }

    /// <summary>Gets or sets the veterinarian.</summary>
    public string? Veterinarian { get; set; }

    /// <summary>Gets or sets the dosage.</summary>
    public string? Dosage { get; set; }

    /// <summary>Gets or sets the application method.</summary>
    public string? ApplicationMethod { get; set; }

    /// <summary>Gets or sets the withdrawal period in days.</summary>
    public int WithdrawalDays { get; set; }

    /// <summary>Gets or sets the first date after the withdrawal period.</summary>
    public DateOnly WithdrawalEndDate { get; set; }

    /// <summary>Gets or sets free notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
