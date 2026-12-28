// <copyright file="RecordTaxTransactionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>
/// Handles <see cref="RecordTaxTransactionCommand"/>: one ledger row per rate interval, converted with the euro reference rates of the supply, and
/// the threshold snapshot, in one transaction.
/// </summary>
/// <param name="determination">The determination.</param>
/// <param name="converter">The currency converter.</param>
/// <param name="transactions">The ledger.</param>
/// <param name="settings">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordTaxTransactionCommandHandler(
    TaxDeterminationService determination,
    TaxCurrencyConverter converter,
    IRepository<TaxEngineTransaction> transactions,
    TaxSettingsStore settings,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordTaxTransactionCommand, TaxDeterminationDto>
{
    /// <inheritdoc/>
    public Task<TaxDeterminationDto> Handle(RecordTaxTransactionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxDeterminationDto> HandleCoreAsync(RecordTaxTransactionCommand request, CancellationToken cancellationToken)
    {
        var input = request.Line.ToInput();
        if (string.Equals(input.SellerCountry, input.ShipToCountry, StringComparison.Ordinal))
        {
            throw TaxEngineErrors.NotCrossBorder();
        }

        var treatment = await determination.DetermineAsync(input, cancellationToken).ConfigureAwait(false);
        var documentType = string.IsNullOrEmpty(request.DocumentType) ? "invoice" : request.DocumentType;
        var sign = string.Equals(documentType, "credit_note", StringComparison.Ordinal) ? -1 : 1;
        var day = input.PeriodStart;

        var rows = new List<TaxEngineTransaction>();
        foreach (var line in treatment.LineItems)
        {
            var net = line.NetAmount * sign;
            var netEur = await converter.ToEurAsync(net, input.Currency, day, cancellationToken).ConfigureAwait(false)
                ?? throw TaxEngineErrors.ExchangeRateMissing();
            var netChf = await converter.ToChfAsync(net, input.Currency, day, cancellationToken).ConfigureAwait(false)
                ?? throw TaxEngineErrors.ExchangeRateMissing();
            var vatEur = await converter.ToEurAsync(line.VatAmount * sign, input.Currency, day, cancellationToken).ConfigureAwait(false)
                ?? throw TaxEngineErrors.ExchangeRateMissing();
            rows.Add(new TaxEngineTransaction
            {
                InvoiceId = request.InvoiceId,
                DocumentNumber = request.DocumentNumber!,
                DocumentType = documentType,
                TransactionDate = input.InvoiceDate,
                SupplyDate = line.PeriodStart,
                SellerCountry = input.SellerCountry,
                ShipToCountry = input.ShipToCountry,
                BuyerType = input.BuyerType,
                ProductGroup = input.ProductGroup,
                Regime = treatment.MatchedRule.Regime,
                VatCode = treatment.VatCode.Code,
                TaxCategory = treatment.RateVatCode.TaxCategory,
                SdiNaturaCode = treatment.SdiNaturaCodeIt,
                Currency = input.Currency,
                NetAmount = net,
                NetAmountEur = netEur,
                NetAmountChf = netChf,
                VatRate = line.RatePercent,
                VatAmountEur = vatEur,
                LipeExcluded = treatment.Flags.Contains("lipe_excluded", StringComparer.Ordinal),
            });
        }

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            foreach (var row in rows)
            {
                await transactions.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            _ = await settings.SaveAsync(day, static _ => { }, cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return treatment with
        {
            LedgerEntries = [.. rows.Select(r => new TaxLedgerEntryDto(r.Id, r.DocumentNumber, r.SupplyDate, r.Regime, r.NetAmountEur, r.VatAmountEur))],
        };
    }
}
