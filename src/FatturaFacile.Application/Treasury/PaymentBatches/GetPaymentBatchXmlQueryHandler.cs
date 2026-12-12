// <copyright file="GetPaymentBatchXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="GetPaymentBatchXmlQuery"/> (Laravel "PaymentFactoryService::generatePain001Xml"): once exported the file never
/// changes, before it is built again with a new message identification.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="renderer">The pain.001 renderer.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPaymentBatchXmlQueryHandler(
    IRepository<PaymentBatch> batches,
    IRepository<PaymentLine> lines,
    IRepository<BankAccount> bankAccounts,
    PaymentBatchXmlRenderer renderer,
    IDateTimeProvider clock)
    : IRequestHandler<GetPaymentBatchXmlQuery, PaymentBatchFileDto>
{
    /// <inheritdoc/>
    public Task<PaymentBatchFileDto> Handle(GetPaymentBatchXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchFileDto> HandleCoreAsync(GetPaymentBatchXmlQuery query, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(query.BatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        var name = batch.BatchReference + ".xml";
        if (batch.Pain001Xml is { } frozen)
        {
            return new PaymentBatchFileDto(name, frozen);
        }

        var account = await bankAccounts.GetByIdAsync(batch.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var payments = await lines.ListAsync(l => l.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        var xml = await renderer.RenderAsync(batch, [.. payments.OrderBy(l => l.LineNumber)], account, PaymentBatchXmlRenderer.NewMessageId(batch.Id, clock.UtcNow), cancellationToken).ConfigureAwait(false);
        return new PaymentBatchFileDto(name, xml);
    }
}
