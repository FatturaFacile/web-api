// <copyright file="PaymentBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A batch of credit transfers sent to the bank as one pain.001 file, table "payment_batches" (Laravel "PaymentBatch"). It is prepared,
/// submitted, approved by a second person, exported and finally settled by the outcome of the bank.
/// </summary>
public sealed class PaymentBatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest batch reference.</summary>
    public const int ReferenceMaxLength = 50;

    /// <summary>The longest payment method.</summary>
    public const int MethodMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentBatch"/> class, a draft.
    /// </summary>
    /// <param name="bankAccountId">The bank account the payments leave.</param>
    /// <param name="batchReference">The reference of the batch.</param>
    /// <param name="paymentMethod">The payment method, see <see cref="PaymentBatchMethods"/>.</param>
    /// <param name="format">The payment file format, see <see cref="PaymentProposalFormats"/>.</param>
    /// <param name="painVersion">The pain.001 version ("03" or "09").</param>
    /// <param name="executionDate">The day the bank executes the payments.</param>
    /// <param name="currency">The ISO 4217 currency.</param>
    /// <param name="preparedBy">The user who prepared the batch, who cannot approve it.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public PaymentBatch(Guid bankAccountId, string batchReference, string paymentMethod, string format, string painVersion, DateOnly executionDate, string currency, Guid? preparedBy)
    {
        BankAccountId = bankAccountId;
        BatchReference = CatalogText.Required(batchReference, ReferenceMaxLength, nameof(batchReference));
        PaymentMethod = CatalogText.Required(paymentMethod, MethodMaxLength, nameof(paymentMethod));
        Format = CatalogText.Required(format, 30, nameof(format));
        PainVersion = CatalogText.Required(painVersion, 2, nameof(painVersion));
        ExecutionDate = executionDate;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        PreparedBy = preparedBy;
        Status = PaymentBatchStatuses.Draft;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentBatch"/> class for the persistence layer.
    /// </summary>
    private PaymentBatch()
    {
        BatchReference = string.Empty;
        PaymentMethod = string.Empty;
        Format = string.Empty;
        PainVersion = string.Empty;
        Currency = string.Empty;
        Status = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the bank account the payments leave.</summary>
    public Guid BankAccountId { get; }

    /// <summary>Gets the reference of the batch.</summary>
    public string BatchReference { get; }

    /// <summary>Gets the payment method, see <see cref="PaymentBatchMethods"/>.</summary>
    public string PaymentMethod { get; }

    /// <summary>Gets the payment file format.</summary>
    public string Format { get; }

    /// <summary>Gets the pain.001 version.</summary>
    public string PainVersion { get; }

    /// <summary>Gets the day the bank executes the payments.</summary>
    public DateOnly ExecutionDate { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the sum of the payments.</summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>Gets the number of payments.</summary>
    public int ItemCount { get; private set; }

    /// <summary>Gets the status, see <see cref="PaymentBatchStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the user who prepared the batch; the proposal author when the batch comes from a proposal.</summary>
    public Guid? PreparedBy { get; }

    /// <summary>Gets the pain.001 file frozen at the export, or <see langword="null"/> before it.</summary>
    public string? Pain001Xml { get; private set; }

    /// <summary>Gets the message identification of the exported pain.001 file.</summary>
    public string? Pain001MessageId { get; private set; }

    /// <summary>Gets the SHA-256 of the pain.001 file.</summary>
    public string? XmlSha256 { get; private set; }

    /// <summary>Gets when the file was exported.</summary>
    public DateTime? ExportedAt { get; private set; }

    /// <summary>Gets the user who exported the file.</summary>
    public Guid? ExportedBy { get; private set; }

    /// <summary>Gets a value indicating whether the file was exported, wholly or partly settled.</summary>
    public bool HasBeenExported => IsIn(PaymentBatchStatuses.Exported, PaymentBatchStatuses.PartiallyExecuted, PaymentBatchStatuses.Executed);

    /// <summary>Gets a value indicating whether the batch waits for the outcome of the bank.</summary>
    public bool AwaitsOutcome => IsIn(PaymentBatchStatuses.Exported, PaymentBatchStatuses.PartiallyExecuted);

    /// <summary>Gets a value indicating whether the bank executed some payments, so the batch cannot be cancelled.</summary>
    public bool IsSettled => IsIn(PaymentBatchStatuses.PartiallyExecuted, PaymentBatchStatuses.Executed);

    /// <summary>Gets a value indicating whether the batch is a Ri.Ba. collection, with its own file and outcome.</summary>
    public bool IsRiba => string.Equals(PaymentMethod, PaymentBatchMethods.Riba, StringComparison.Ordinal);

    /// <summary>Gets the payment file flow the batch was prepared with, or <see langword="null"/>.</summary>
    public string? PaymentFlow { get; private set; }

    /// <summary>Gets the CUC the CBI file carries.</summary>
    public string? CbiCuc { get; private set; }

    /// <summary>Gets the category purpose of the file, if any.</summary>
    public string? CategoryPurpose { get; private set; }

    /// <summary>Gets the charge bearer of the file, if any.</summary>
    public string? ChargeBearer { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the options of the payment file flow, which the exported file carries.
    /// </summary>
    /// <param name="paymentFlow">The flow.</param>
    /// <param name="cbiCuc">The CUC, for the CBI flow.</param>
    /// <param name="categoryPurpose">The category purpose, if any.</param>
    /// <param name="chargeBearer">The charge bearer, if any.</param>
    public void SetFlowOptions(string paymentFlow, string? cbiCuc, string? categoryPurpose, string? chargeBearer)
    {
        PaymentFlow = CatalogText.Required(paymentFlow, 30, nameof(paymentFlow));
        CbiCuc = CatalogText.Optional(cbiCuc, 8, nameof(cbiCuc));
        CategoryPurpose = CatalogText.Optional(categoryPurpose, 4, nameof(categoryPurpose));
        ChargeBearer = CatalogText.Optional(chargeBearer, 4, nameof(chargeBearer));
    }

    /// <summary>
    /// Tells whether the status is one of the given ones.
    /// </summary>
    /// <param name="statuses">The statuses.</param>
    /// <returns><see langword="true"/> when the batch is in one of them.</returns>
    public bool IsIn(params string[] statuses)
    {
        ArgumentNullException.ThrowIfNull(statuses);
        return statuses.Contains(Status, StringComparer.Ordinal);
    }

    /// <summary>
    /// Sets the totals of the batch.
    /// </summary>
    /// <param name="totalAmount">The sum of the payments.</param>
    /// <param name="itemCount">The number of payments.</param>
    public void SetTotals(decimal totalAmount, int itemCount)
    {
        TotalAmount = totalAmount;
        ItemCount = itemCount;
    }

    /// <summary>
    /// Records the hash of the preview of the pain.001 file.
    /// </summary>
    /// <param name="xmlSha256">The SHA-256 of the file.</param>
    public void SetPreviewHash(string xmlSha256) => XmlSha256 = CatalogText.Required(xmlSha256, 64, nameof(xmlSha256));

    /// <summary>
    /// Submits the batch to the approval.
    /// </summary>
    public void SubmitForApproval() => Status = PaymentBatchStatuses.PendingApproval;

    /// <summary>
    /// Records the approval.
    /// </summary>
    public void Approve() => Status = PaymentBatchStatuses.Approved;

    /// <summary>
    /// Freezes the pain.001 file given to the bank.
    /// </summary>
    /// <param name="xml">The file.</param>
    /// <param name="messageId">The message identification.</param>
    /// <param name="xmlSha256">The SHA-256 of the file.</param>
    /// <param name="at">When the file is exported.</param>
    /// <param name="by">The user who exports it.</param>
    public void Export(string xml, string messageId, string xmlSha256, DateTime at, Guid? by)
    {
        Pain001Xml = xml;
        Pain001MessageId = CatalogText.Required(messageId, 50, nameof(messageId));
        XmlSha256 = CatalogText.Required(xmlSha256, 64, nameof(xmlSha256));
        ExportedAt = at;
        ExportedBy = by;
        Status = PaymentBatchStatuses.Exported;
    }

    /// <summary>
    /// Records the export of the CBI flat file of a Ri.Ba. batch: the file lives on the presentation, the batch keeps its hash.
    /// </summary>
    /// <param name="fileSha256">The SHA-256 of the file.</param>
    /// <param name="at">When the file is exported.</param>
    /// <param name="by">The user who exports it.</param>
    public void ExportFlatFile(string fileSha256, DateTime at, Guid? by)
    {
        XmlSha256 = CatalogText.Required(fileSha256, 64, nameof(fileSha256));
        ExportedAt = at;
        ExportedBy = by;
        Status = PaymentBatchStatuses.Exported;
    }

    /// <summary>
    /// Moves the batch to the status the outcome of the bank gives it.
    /// </summary>
    /// <param name="status">The new status.</param>
    public void Settle(string status) => Status = CatalogText.Required(status, 30, nameof(status));

    /// <summary>
    /// Cancels the batch: it ends rejected.
    /// </summary>
    public void Cancel() => Status = PaymentBatchStatuses.Rejected;
}
