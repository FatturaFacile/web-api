// <copyright file="SendOaiForeignInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="SendOaiForeignInvoiceCommand"/>.</summary>
/// <param name="rows">The invoices.</param>
/// <param name="repository">The invoice repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendOaiForeignInvoiceCommandHandler(
    OaiInvoices rows,
    IRepository<OaiInvoice> repository,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<SendOaiForeignInvoiceCommand, OaiInvoiceDto>
{
    /// <inheritdoc/>
    public Task<OaiInvoiceDto> Handle(SendOaiForeignInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiInvoiceDto> HandleCoreAsync(SendOaiForeignInvoiceCommand request, CancellationToken cancellationToken)
    {
        var payload = OaiPayloadFields.ForForeignInvoice(request.Body);
        var sender = payload["sender"] as JsonObject;
        var row = new OaiInvoice
        {
            Country = request.Country,
            FiscalId = OaiText.Cut(OaiRemoteValues.Text(sender, "fiscal_id", "vat_id", "vat_number"), 40),
            DocumentType = OaiText.Cut(OaiText.Read(payload, "type"), 10),
            DocumentNumber = OaiText.Cut(OaiText.Read(payload, "document_number"), 60),
            IssueDate = OaiRemoteValues.Day(OaiText.Read(payload, "issue_date")),
            Currency = OaiText.Cut(OaiRemoteValues.Text(payload, "currency"), 3) ?? "EUR",
            TotalAmountExcludingTax = OaiRemoteValues.Amount(payload, "total_amount_excluding_tax", "amount_excluding_tax"),
            TotalTaxAmount = OaiRemoteValues.Amount(payload, "total_tax_amount", "tax_amount"),
            TotalAmountIncludingTax = OaiRemoteValues.Amount(payload, "total_amount_including_tax"),
            SenderJson = sender?.ToJsonString(),
            RecipientJson = (payload["recipient"] as JsonObject)?.ToJsonString(),
            RequestPayloadJson = payload.ToJsonString(),
            LocalInvoiceId = OaiText.Read(request.Body, "local_invoice_id"),
            NextAttemptAt = clock.UtcNow,
        };
        await repository.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await rows.RecordAsync(row, "queued", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiInvoiceDto>(row);
    }
}
