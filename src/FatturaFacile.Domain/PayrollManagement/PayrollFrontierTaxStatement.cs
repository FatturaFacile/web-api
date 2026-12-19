// <copyright file="PayrollFrontierTaxStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The annual Art. 165 TUIR statement of a new frontier worker, frozen with the exchange rate it was calculated with.</summary>
public sealed class PayrollFrontierTaxStatement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the calendar year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the regime the statement was calculated for.</summary>
    public string Regime { get; set; } = PayrollFrontierRegimes.New;

    /// <summary>Gets or sets the CHF/EUR rate.</summary>
    public decimal ExchangeRate { get; set; }

    /// <summary>Gets or sets the gross income in euro.</summary>
    public decimal GrossEur { get; set; }

    /// <summary>Gets or sets the IRPEF taxable base in euro.</summary>
    public decimal TaxableBaseEur { get; set; }

    /// <summary>Gets or sets the Swiss tax paid in euro.</summary>
    public decimal SwissTaxPaidEur { get; set; }

    /// <summary>Gets or sets the foreign tax credit in euro.</summary>
    public decimal CreditArt165Eur { get; set; }

    /// <summary>Gets or sets the residual IRPEF in euro.</summary>
    public decimal ResidualIrpefEur { get; set; }

    /// <summary>Gets or sets the whole statement as JSON.</summary>
    public string Figures { get; set; } = "{}";

    /// <summary>Gets or sets when the statement was frozen.</summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>Gets or sets who froze the statement.</summary>
    public Guid? GeneratedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
