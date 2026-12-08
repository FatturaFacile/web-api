// <copyright file="CreateBezugsteuerEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Handles <see cref="CreateBezugsteuerEntryCommand"/>: the amount in Swiss francs is the net amount times the exchange rate, the
/// tax comes from <see cref="BezugsteuerCalculator"/> and the entry is confirmed by the user who typed it in. A foreign currency
/// needs an exchange rate.
/// </summary>
/// <param name="entries">The reverse-charge entry repository.</param>
/// <param name="configProvider">The Swiss VAT configuration provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateBezugsteuerEntryCommandHandler(
    IRepository<SwissVatBezugsteuerEntry> entries,
    SwissVatConfigProvider configProvider,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateBezugsteuerEntryCommand, SwissVatBezugsteuerDto>
{
    /// <inheritdoc/>
    public Task<SwissVatBezugsteuerDto> Handle(CreateBezugsteuerEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatBezugsteuerDto> HandleCoreAsync(CreateBezugsteuerEntryCommand command, CancellationToken cancellationToken)
    {
        var settings = await configProvider.ValuesAsync(cancellationToken).ConfigureAwait(false);
        var currency = (command.Currency ?? SwissVatVocabulary.DefaultCurrency).Trim().ToUpperInvariant();
        var isHomeCurrency = string.Equals(currency, SwissVatVocabulary.DefaultCurrency, StringComparison.Ordinal);
        if (command.ExchangeRate is null && !isHomeCurrency)
        {
            throw SwissVatRefusals.Refuse("exchange_rate", "The exchange rate field is required when the currency is not CHF.");
        }

        var net = command.OriginalNetAmount.GetValueOrDefault();
        var rate = command.ExchangeRate ?? 1m;
        var netChf = Math.Round(net * rate, 2, MidpointRounding.AwayFromZero);
        var date = command.InvoiceDate.GetValueOrDefault();
        var figures = BezugsteuerCalculator.Compute(netChf, date, command.VatRatePercent, settings);
        var entry = new SwissVatBezugsteuerEntry(new SwissVatBezugsteuerValues(
            SourceDocumentType: null,
            SourceDocumentId: null,
            command.SupplierId,
            command.SupplierName!,
            command.SupplierCountry!,
            command.SupplierVatNumber,
            command.InvoiceNumber,
            date,
            command.ServiceCategory ?? SwissVatVocabulary.ServiceOther,
            command.Description!,
            currency,
            net,
            rate,
            netChf,
            figures.RatePercent,
            figures.TaxAmountChf,
            figures.DeductibleInputTaxChf,
            figures.AfcBox,
            SwissVatVocabulary.SourceManual,
            DetectionReason: null));
        entry.Confirm(currentUser.UserId, clock.UtcNow);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatBezugsteuerDto.From(entry);
    }
}
