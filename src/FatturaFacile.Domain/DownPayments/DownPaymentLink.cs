// <copyright file="DownPaymentLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The analytical ledger of a chain (table "down_payment_links", Laravel "DownPaymentLink"): one link per advance invoice, pro-forma
/// request, deposit, credit note or final settlement invoice, with the VAT-rate breakdown of what it states.
/// </summary>
public sealed class DownPaymentLink : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DownPaymentLink"/> class.
    /// </summary>
    /// <param name="chainId">The chain.</param>
    /// <param name="sourceType">The kind of source of the chain.</param>
    /// <param name="sourceId">The source of the chain.</param>
    /// <param name="linkType">The kind of document, see <see cref="LinkTypes"/>.</param>
    /// <param name="status">The status, see <see cref="LinkStatuses"/>.</param>
    public DownPaymentLink(Guid chainId, string sourceType, Guid sourceId, string linkType, string status)
    {
        ArgumentNullException.ThrowIfNull(sourceType);
        ArgumentNullException.ThrowIfNull(linkType);
        ArgumentNullException.ThrowIfNull(status);
        ChainId = chainId;
        SourceType = sourceType;
        SourceId = sourceId;
        LinkType = linkType;
        Status = status;
    }

    /// <summary>Initializes a new instance of the <see cref="DownPaymentLink"/> class for the persistence layer.</summary>
    private DownPaymentLink()
    {
        SourceType = SourceTypes.SalesOrder;
        LinkType = LinkTypes.AdvanceInvoiceTd02;
        Status = LinkStatuses.Issued;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the chain.</summary>
    public Guid ChainId { get; }

    /// <summary>Gets the kind of source of the chain.</summary>
    public string SourceType { get; }

    /// <summary>Gets the source of the chain.</summary>
    public Guid SourceId { get; }

    /// <summary>Gets the installment the document came from.</summary>
    public Guid? InstallmentId { get; private set; }

    /// <summary>Gets the kind of document.</summary>
    public string LinkType { get; }

    /// <summary>Gets the document (invoice, pro-forma or deposit receipt).</summary>
    public Guid? DocumentId { get; private set; }

    /// <summary>Gets the number of the document.</summary>
    public string? DocumentNumber { get; private set; }

    /// <summary>Gets the date of the document.</summary>
    public DateOnly? DocumentDate { get; private set; }

    /// <summary>Gets the link this one derives from (the advance of a credit note, the request of an advance).</summary>
    public Guid? ParentLinkId { get; private set; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the net amount.</summary>
    public decimal NetAmount { get; private set; }

    /// <summary>Gets the VAT amount.</summary>
    public decimal VatAmount { get; private set; }

    /// <summary>Gets the gross amount.</summary>
    public decimal GrossAmount { get; private set; }

    /// <summary>Gets the gross credited by credit notes.</summary>
    public decimal CreditedGrossAmount { get; private set; }

    /// <summary>Gets the gross deducted by the final invoice.</summary>
    public decimal SettledGrossAmount { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Sets the document the link records.</summary>
    /// <param name="documentId">The document.</param>
    /// <param name="number">Its number.</param>
    /// <param name="date">Its date.</param>
    public void SetDocument(Guid? documentId, string? number, DateOnly? date)
    {
        DocumentId = documentId;
        DocumentNumber = number;
        DocumentDate = date;
    }

    /// <summary>Sets the installment and the parent link.</summary>
    /// <param name="installmentId">The installment.</param>
    /// <param name="parentLinkId">The parent link.</param>
    public void SetOrigin(Guid? installmentId, Guid? parentLinkId)
    {
        InstallmentId = installmentId;
        ParentLinkId = parentLinkId;
    }

    /// <summary>Sets the amounts the document states.</summary>
    /// <param name="net">The net.</param>
    /// <param name="vat">The VAT.</param>
    /// <param name="gross">The gross.</param>
    public void SetAmounts(decimal net, decimal vat, decimal gross)
    {
        NetAmount = net;
        VatAmount = vat;
        GrossAmount = gross;
    }

    /// <summary>Changes the status.</summary>
    /// <param name="status">The new status.</param>
    public void ChangeStatus(string status)
    {
        ArgumentNullException.ThrowIfNull(status);
        Status = status;
    }

    /// <summary>Adds a credit note to the gross credited.</summary>
    /// <param name="gross">The gross of the credit note.</param>
    public void AddCredited(decimal gross) => CreditedGrossAmount = Math.Round(CreditedGrossAmount + gross, 2, MidpointRounding.AwayFromZero);

    /// <summary>Adds a deduction of the final invoice to the gross settled.</summary>
    /// <param name="gross">The gross deducted.</param>
    public void AddSettled(decimal gross) => SettledGrossAmount = Math.Round(SettledGrossAmount + gross, 2, MidpointRounding.AwayFromZero);

    /// <summary>Gets the gross still deductible from the final invoice: invoiced less credited and already deducted.</summary>
    /// <returns>The residual, never negative.</returns>
    public decimal ResidualGross() => Math.Max(0m, Math.Round(GrossAmount - CreditedGrossAmount - SettledGrossAmount, 2, MidpointRounding.AwayFromZero));
}
