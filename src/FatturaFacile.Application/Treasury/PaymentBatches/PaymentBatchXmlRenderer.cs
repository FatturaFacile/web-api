// <copyright file="PaymentBatchXmlRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Treasury.PaymentFlows;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Renders the pain.001 file of a payment batch (Laravel "PaymentFactoryService::buildPain001"): the debtor is the legal name of the
/// tenant, or the name of the bank when the tenant has none, and the payments are the lines of the batch.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class PaymentBatchXmlRenderer(IRepository<Tenant> tenants, ITenantProvider tenantProvider, IDateTimeProvider clock)
{
    /// <summary>
    /// Builds the message identification of the file of a batch. It ends with the random part of the identifier: the leading characters
    /// are a timestamp, shared by batches created within a minute of each other.
    /// </summary>
    /// <param name="batchId">The batch.</param>
    /// <param name="now">The moment of the export.</param>
    /// <returns>The identification, such as "MSG-20260101120000-9f3a61c4".</returns>
    public static string NewMessageId(Guid batchId, DateTime now) =>
        string.Create(CultureInfo.InvariantCulture, $"MSG-{now:yyyyMMddHHmmss}-{batchId.ToString("N")[^8..]}");

    /// <summary>
    /// Renders the file.
    /// </summary>
    /// <param name="batch">The batch.</param>
    /// <param name="lines">The payments, in order.</param>
    /// <param name="account">The bank account the payments leave.</param>
    /// <param name="messageId">The message identification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML text.</returns>
    public Task<string> RenderAsync(PaymentBatch batch, IReadOnlyList<PaymentLine> lines, BankAccount account, string messageId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(account);
        ArgumentException.ThrowIfNullOrWhiteSpace(messageId);
        return RenderCoreAsync(batch, lines, account, messageId, cancellationToken);
    }

    private async Task<string> RenderCoreAsync(PaymentBatch batch, IReadOnlyList<PaymentLine> lines, BankAccount account, string messageId, CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } tenantId
            ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            : null;
        var debtor = string.IsNullOrWhiteSpace(tenant?.LegalName) ? account.BankName : tenant.LegalName;
        var scheme = string.Equals(batch.Format, PaymentProposalFormats.IsoPain001Ch, StringComparison.Ordinal) ? Pain001Builder.SchemeCh : Pain001Builder.SchemeIt;
        var payments = lines
            .OrderBy(l => l.LineNumber)
            .Select(l => new Pain001Payment(l.EndToEndId, l.RecipientName, l.RecipientIban, l.Amount, l.RemittanceReference ?? string.Empty))
            .ToList();
        var document = new Pain001Document(messageId, clock.UtcNow, batch.PainVersion, scheme, debtor, account.Iban, batch.Currency, batch.ExecutionDate, payments);
        var xml = Pain001Builder.Build(document);
        return batch.PaymentFlow is null ? xml : PaymentFlowXmlDecorator.Apply(xml, batch.CbiCuc, batch.CategoryPurpose, batch.ChargeBearer, lines);
    }
}
