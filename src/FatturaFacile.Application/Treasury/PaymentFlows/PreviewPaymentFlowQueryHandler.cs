// <copyright file="PreviewPaymentFlowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>Handles <see cref="PreviewPaymentFlowQuery"/>: the file is checked against its XML schema; nothing is stored.</summary>
/// <param name="preparer">The preparer.</param>
/// <param name="renderer">The pain.001 renderer.</param>
/// <param name="clock">The clock.</param>
public sealed class PreviewPaymentFlowQueryHandler(PaymentFlowPreparer preparer, PaymentBatchXmlRenderer renderer, IDateTimeProvider clock)
    : IRequestHandler<PreviewPaymentFlowQuery, PaymentFlowFileDto>
{
    /// <inheritdoc/>
    public Task<PaymentFlowFileDto> Handle(PreviewPaymentFlowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentFlowFileDto> HandleCoreAsync(PreviewPaymentFlowQuery query, CancellationToken cancellationToken)
    {
        var prepared = await preparer.PrepareAsync(query, cancellationToken).ConfigureAwait(false);
        var draft = prepared.Draft;
        var batch = new PaymentBatch(prepared.Account.Id, "PREVIEW", draft.Method!, draft.Format!, draft.PainVersion!, draft.ExecutionDate, draft.Currency!, draft.PreparedBy);
        draft.Configure!(batch);
        var lines = prepared.Lines
            .Select((p, index) =>
            {
                var line = new PaymentLine(batch.Id, index + 1, p.RecipientName, p.RecipientIban, p.Amount, p.Currency!, "INSTR-" + (index + 1).ToString(CultureInfo.InvariantCulture), p.EndToEndId!, draft.ExecutionDate);
                line.SetReferences("supplier", recipientId: null, p.RecipientBic, p.RemittanceReference ?? "Payment for invoices", p.StructuredCreditorRef, p.InvoiceId);
                return line;
            })
            .ToList();
        var now = clock.UtcNow;
        var messageId = PaymentBatchXmlRenderer.NewMessageId(batch.Id, now);
        var xml = await renderer.RenderAsync(batch, lines, prepared.Account, messageId, cancellationToken).ConfigureAwait(false);
        PaymentFlowXmlDecorator.EnsureSchema(xml);
        return new PaymentFlowFileDto(
            prepared.Flow.Flow,
            prepared.Flow.PainVersion,
            messageId,
            lines.Count,
            lines.Sum(l => l.Amount),
            batch.Currency,
            string.Create(CultureInfo.InvariantCulture, $"{prepared.Flow.Flow}_{now:yyyyMMdd_HHmmss}.xml"),
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml))),
            xml);
    }
}
