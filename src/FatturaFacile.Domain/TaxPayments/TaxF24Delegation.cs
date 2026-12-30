// <copyright file="TaxF24Delegation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>A Modello F24 delegation of the tax payment compliance module ("tpc_f24_delegations").</summary>
public sealed class TaxF24Delegation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the progressive reference, F24-year-number.</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>Gets or sets the model layout, see <see cref="TaxF24ModelTypes"/>.</summary>
    public string ModelType { get; set; } = TaxF24ModelTypes.Ordinario;

    /// <summary>Gets or sets the payment due date.</summary>
    public DateOnly PaymentDueDate { get; set; }

    /// <summary>Gets or sets the fiscal code of the taxpayer.</summary>
    public string TaxpayerFiscalCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the VAT number.</summary>
    public string? VatNumber { get; set; }

    /// <summary>Gets or sets the name of the taxpayer.</summary>
    public string? TaxpayerName { get; set; }

    /// <summary>Gets or sets the debit and credit subtotal of every section, as JSON.</summary>
    public string? SectionSubtotals { get; set; }

    /// <summary>Gets or sets the total of the debits.</summary>
    public decimal TotalDebit { get; set; }

    /// <summary>Gets or sets the total of the offset credits.</summary>
    public decimal TotalCreditOffset { get; set; }

    /// <summary>Gets or sets the amount to pay.</summary>
    public decimal FinalNetBalance { get; set; }

    /// <summary>Gets or sets the transmission channel, see <see cref="TaxTransmissionChannels"/>.</summary>
    public string TransmissionChannel { get; set; } = TaxTransmissionChannels.CbiHomeBanking;

    /// <summary>Gets or sets the status, see <see cref="TaxF24Statuses"/>.</summary>
    public string Status { get; set; } = TaxF24Statuses.Draft;

    /// <summary>Gets or sets the ERP sources of a compiled delegation, as JSON.</summary>
    public string? CompileSources { get; set; }

    /// <summary>Gets or sets the path of the exported PDF.</summary>
    public string? PdfPath { get; set; }

    /// <summary>Gets or sets the name of the telematic flow.</summary>
    public string? TelematicFileName { get; set; }

    /// <summary>Gets or sets the telematic flow.</summary>
    public string? TelematicFileContent { get; set; }

    /// <summary>Gets or sets the hash of the telematic flow.</summary>
    public string? TelematicFileHash { get; set; }

    /// <summary>Gets or sets when the package was exported.</summary>
    public DateTime? ExportedAt { get; set; }

    /// <summary>Gets or sets the path of the quietanza.</summary>
    public string? QuietanzaPdfPath { get; set; }

    /// <summary>Gets or sets the protocol number of the quietanza.</summary>
    public string? QuietanzaProtocolNumber { get; set; }

    /// <summary>Gets or sets the payment date of the quietanza.</summary>
    public DateOnly? QuietanzaPaidOn { get; set; }

    /// <summary>Gets or sets the bank account that pays.</summary>
    public Guid? BankAccountId { get; set; }

    /// <summary>Gets or sets the journal entry of the delegation.</summary>
    public Guid? AccountingJournalEntryId { get; set; }

    /// <summary>Gets or sets the journal entry of the payment.</summary>
    public Guid? PaymentJournalEntryId { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
