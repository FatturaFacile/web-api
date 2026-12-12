// <copyright file="PaymentExecution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The export of a payment batch to the bank and the outcome the bank gave back, table "payment_executions" (Laravel "PaymentExecution").
/// </summary>
public sealed class PaymentExecution : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The protocol of a SEPA pain.001 file.</summary>
    public const string SepaProtocol = "sepa_pain001";

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentExecution"/> class.
    /// </summary>
    /// <param name="paymentBatchId">The batch.</param>
    /// <param name="protocol">The protocol the file is sent with.</param>
    public PaymentExecution(Guid paymentBatchId, string protocol)
    {
        PaymentBatchId = paymentBatchId;
        Protocol = CatalogText.Required(protocol, 30, nameof(protocol));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentExecution"/> class for the persistence layer.
    /// </summary>
    private PaymentExecution()
    {
        Protocol = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the batch.</summary>
    public Guid PaymentBatchId { get; }

    /// <summary>Gets the protocol the file is sent with.</summary>
    public string Protocol { get; }

    /// <summary>Gets the reference of the bank for the transmission.</summary>
    public string? BankTransmissionReference { get; private set; }

    /// <summary>Gets the status code of the pain.002 report (ACCP, ACWC, RJCT, PDNG, or MANUAL).</summary>
    public string? Pain002StatusCode { get; private set; }

    /// <summary>Gets when the bank cleared the payments.</summary>
    public DateTime? ClearingTimestamp { get; private set; }

    /// <summary>Gets the response of the bank, as JSON.</summary>
    public string? ResponsePayloadJson { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the outcome of the bank.
    /// </summary>
    /// <param name="bankReference">The reference of the bank.</param>
    /// <param name="statusCode">The status code.</param>
    /// <param name="clearedAt">When the payments cleared, if some did.</param>
    /// <param name="payloadJson">The response, as JSON.</param>
    public void RecordOutcome(string bankReference, string statusCode, DateTime? clearedAt, string payloadJson)
    {
        ArgumentNullException.ThrowIfNull(statusCode);
        BankTransmissionReference = CatalogText.Optional(bankReference, 100, nameof(bankReference));
        Pain002StatusCode = CatalogText.Optional(statusCode.Length > 20 ? statusCode[..20] : statusCode, 20, nameof(statusCode));
        ClearingTimestamp = clearedAt;
        ResponsePayloadJson = payloadJson;
    }
}
