// <copyright file="SendOaiItalianInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="SendOaiItalianInvoiceCommand"/>. The invoice is saved before anything is sent.</summary>
/// <param name="rows">The invoices.</param>
/// <param name="repository">The invoice repository.</param>
/// <param name="transmitter">The transmitter.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendOaiItalianInvoiceCommandHandler(
    OaiInvoices rows,
    IRepository<OaiInvoice> repository,
    OaiInvoiceTransmitter transmitter,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<SendOaiItalianInvoiceCommand, OaiInvoiceSendResultDto>
{
    /// <inheritdoc/>
    public Task<OaiInvoiceSendResultDto> Handle(SendOaiItalianInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiInvoiceSendResultDto> HandleCoreAsync(SendOaiItalianInvoiceCommand request, CancellationToken cancellationToken)
    {
        var xml = request.Xml ?? string.Empty;
        var facts = OaiFatturaXml.Inspect(xml);
        var now = request.SendNow == true || !string.IsNullOrEmpty(request.SignatureUser);
        var sender = OaiInvoiceParties.Of(("name", facts.IssuerName), ("vat_id", facts.IssuerVat));
        var recipient = OaiInvoiceParties.Of(("name", facts.RecipientName), ("code", facts.RecipientCode));
        var row = new OaiInvoice
        {
            Country = OaiCountries.Italy,
            FiscalId = OaiText.Cut(facts.IssuerVat, 40),
            DocumentType = OaiText.Cut(facts.DocumentType, 10),
            DocumentNumber = OaiText.Cut(facts.DocumentNumber, 60),
            IssueDate = OaiRemoteValues.Day(facts.IssueDate),
            Currency = OaiText.Cut(facts.Currency, 3) ?? "EUR",
            TotalAmountIncludingTax = facts.Total,
            SenderJson = sender,
            RecipientJson = recipient,
            XmlPayload = xml,
            LocalInvoiceId = request.LocalInvoiceId,
            NextAttemptAt = now ? null : clock.UtcNow,
            ClaimedAt = now ? clock.UtcNow : null,
        };
        await repository.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await rows.RecordAsync(row, "queued", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var refusal = now
            ? await transmitter.TransmitAsync(row, request.SignatureUser, request.SignaturePassword, queued: false, cancellationToken).ConfigureAwait(false)
            : null;
        return refusal is null ? new OaiInvoiceSendResultDto(mapper.Map<OaiInvoiceDto>(row), Queued: !now) : throw refusal;
    }
}
