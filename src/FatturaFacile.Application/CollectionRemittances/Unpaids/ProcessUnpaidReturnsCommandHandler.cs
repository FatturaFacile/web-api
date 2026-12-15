// <copyright file="ProcessUnpaidReturnsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.CollectionRemittances.Files;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Handles <see cref="ProcessUnpaidReturnsCommand"/>.</summary>
/// <param name="items">The receivables.</param>
/// <param name="batches">The remittances.</param>
/// <param name="registrar">The registrar.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="company">The company.</param>
public sealed class ProcessUnpaidReturnsCommandHandler(
    IRepository<CollectionRemittanceItem> items,
    IRepository<CollectionRemittanceBatch> batches,
    UnpaidRegistrar registrar,
    UnpaidPresenter presenter,
    CollectionCompany company) : IRequestHandler<ProcessUnpaidReturnsCommand, UnpaidProcessResultDto>
{
    /// <inheritdoc/>
    public Task<UnpaidProcessResultDto> Handle(ProcessUnpaidReturnsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollectionRemittanceItem?> MatchAsync(ParsedReturn parsed, CancellationToken cancellationToken)
    {
        var reference = parsed.EndToEndId;
        var found = await items.ListAsync(i => i.EndToEndId == reference, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 && parsed.MandateReference is { } mandate)
        {
            var open = await items.ListAsync(
                i => i.MandateReference == mandate && (i.Status == CollectionItemStatuses.Pending || i.Status == CollectionItemStatuses.Presented),
                cancellationToken).ConfigureAwait(false);
            found = [.. open.Where(i => (parsed.Amount ?? i.Amount) == i.Amount).OrderBy(i => i.DueDate)];
        }

        return found.Count > 0 ? found[0] : null;
    }

    private async Task<List<(ParsedReturn Parsed, decimal Penalty, string Channel)>> EntriesAsync(ProcessUnpaidReturnsCommand request, CancellationToken cancellationToken)
    {
        List<(ParsedReturn, decimal, string)> entries = [];
        if (request.Content is { } content && request.Format is { } format)
        {
            var (country, _) = await company.ReadAsync(cancellationToken).ConfigureAwait(false);
            if (!CollectionBatchTypes.ReturnFormats(country).Contains(format, StringComparer.Ordinal))
            {
                throw CollectionErrors.UnsupportedReturnFormat(format, country);
            }

            foreach (var parsed in ReturnFileParser.Parse(format, content))
            {
                entries.Add((
                    parsed with
                    {
                        RTransaction = string.Equals(parsed.ReturnType, "SDD_R_TRANSACTION", StringComparison.Ordinal)
                            ? ReturnReasonCatalog.RTransactionFor(parsed.ReasonCode, parsed.RTransaction)
                            : parsed.RTransaction,
                        ReturnDate = parsed.ReturnDate ?? request.ReturnDate,
                        BankCharges = parsed.BankCharges > 0m ? parsed.BankCharges : request.DefaultBankCharges,
                    },
                    request.DefaultPenaltyRebill,
                    format.ToUpperInvariant()));
            }
        }

        foreach (var manual in request.Entries)
        {
            var id = manual.ItemId;
            var reference = manual.EndToEndId;
            var found = id is { } wanted
                ? await items.ListAsync(i => i.Id == wanted, cancellationToken).ConfigureAwait(false)
                : await items.ListAsync(i => i.EndToEndId == reference, cancellationToken).ConfigureAwait(false);
            var item = found.Count > 0 ? found[0] : throw CollectionErrors.ItemNotFound();
            var batch = await batches.GetByIdAsync(item.BatchId, cancellationToken).ConfigureAwait(false) ?? throw CollectionErrors.BatchNotFound();
            var source = manual.ReasonSource ?? "ISO";
            var iso = ReturnReasonCatalog.ToIso(manual.ReasonCode!, source);
            var type = batch.BatchType switch
            {
                CollectionBatchTypes.SepaSdd => "SDD_R_TRANSACTION",
                CollectionBatchTypes.LsvPlus or CollectionBatchTypes.Bdd => "CH_LSV_REJECTION",
                _ => "UNPAID_RIBA",
            };
            entries.Add((
                new ParsedReturn(item.EndToEndId ?? string.Empty, iso)
                {
                    ReasonSource = source,
                    ReturnType = type,
                    RTransaction = string.Equals(type, "SDD_R_TRANSACTION", StringComparison.Ordinal) ? manual.RTransaction ?? ReturnReasonCatalog.RTransactionFor(iso, fallback: null) : null,
                    Amount = item.Amount,
                    ReturnDate = manual.ReturnDate ?? request.ReturnDate,
                    BankCharges = Math.Round(manual.BankCharges ?? request.DefaultBankCharges, 2, MidpointRounding.AwayFromZero),
                },
                Math.Round(manual.PenaltyRebill ?? request.DefaultPenaltyRebill, 2, MidpointRounding.AwayFromZero),
                "MANUAL"));
        }

        return entries.Count > 0 ? entries : throw CollectionErrors.NoReturnsFound();
    }

    private async Task<UnpaidProcessResultDto> HandleCoreAsync(ProcessUnpaidReturnsCommand request, CancellationToken cancellationToken)
    {
        List<UnpaidMatchDto> matched = [];
        List<UnpaidUnmatchedDto> unmatched = [];
        List<UnpaidReturn> processed = [];
        HashSet<Guid> seen = [];
        foreach (var (parsed, penalty, channel) in await EntriesAsync(request, cancellationToken).ConfigureAwait(false))
        {
            var item = await MatchAsync(parsed, cancellationToken).ConfigureAwait(false);
            if (item is null)
            {
                unmatched.Add(new(parsed.EndToEndId, "item_not_found"));
                continue;
            }

            var batch = await batches.GetByIdAsync(item.BatchId, cancellationToken).ConfigureAwait(false) ?? throw CollectionErrors.BatchNotFound();
            var collected = string.Equals(item.Status, CollectionItemStatuses.Collected, StringComparison.Ordinal);
            var refusal = item.Status switch
            {
                CollectionItemStatuses.UnpaidReturned or CollectionItemStatuses.Recalled => "already_processed",
                _ when string.Equals(batch.AccountingMode, AccountingModes.ProSoluto, StringComparison.Ordinal) => "pro_soluto_no_recourse",
                _ when collected && !string.Equals(batch.BatchType, CollectionBatchTypes.SepaSdd, StringComparison.Ordinal) => "already_settled",
                _ => seen.Add(item.Id) ? null : "already_processed",
            };
            if (refusal is not null)
            {
                unmatched.Add(new(parsed.EndToEndId, refusal));
                continue;
            }

            matched.Add(new(parsed.EndToEndId, item.Id, batch.Id, batch.BatchNumber, item.InstallmentId, item.CustomerId, item.Amount, parsed.ReasonCode, parsed.ReasonSource, parsed.BankCharges, ReturnReasonCatalog.IsCustomerFault(parsed.ReasonCode)));
            if (!request.Preview)
            {
                processed.Add(await registrar.RegisterAsync(item, batch, parsed, penalty, channel, cancellationToken).ConfigureAwait(false));
            }
        }

        return new UnpaidProcessResultDto(request.Preview, matched, unmatched, await presenter.PresentAsync(processed, cancellationToken).ConfigureAwait(false));
    }
}
