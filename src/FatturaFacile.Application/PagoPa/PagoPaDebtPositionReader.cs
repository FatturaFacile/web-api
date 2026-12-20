// <copyright file="PagoPaDebtPositionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Builds the debt positions the API returns: the number of the invoice and, when asked, the QR code and the installments.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="configs">The configurations.</param>
/// <param name="installments">The installments.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PagoPaDebtPositionReader(
    IRepository<Invoice> invoices,
    IRepository<PagoPaIntermediaryConfig> configs,
    IRepository<PagoPaInstallment> installments,
    IMapper mapper)
{
    /// <summary>Presents debt positions.</summary>
    /// <param name="rows">The debt positions.</param>
    /// <param name="withDetails">Whether the QR code and the installments are added.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The map from the identifier of a position to what is returned.</returns>
    public Task<IReadOnlyDictionary<Guid, PagoPaDebtPositionDto>> PresentAsync(IReadOnlyCollection<PagoPaDebtPosition> rows, bool withDetails, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyAsync(rows, withDetails, cancellationToken);
    }

    /// <summary>Presents one debt position.</summary>
    /// <param name="row">The debt position.</param>
    /// <param name="withDetails">Whether the QR code and the installments are added.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What is returned.</returns>
    public Task<PagoPaDebtPositionDto> PresentAsync(PagoPaDebtPosition row, bool withDetails, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return PresentOneAsync(row, withDetails, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, PagoPaDebtPositionDto>> PresentManyAsync(IReadOnlyCollection<PagoPaDebtPosition> rows, bool withDetails, CancellationToken cancellationToken)
    {
        var invoiceIds = rows.Select(r => r.InvoiceId).OfType<Guid>().Distinct().ToList();
        var numbers = invoiceIds.Count == 0
            ? []
            : (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.InvoiceNumber);
        var creditors = new Dictionary<Guid, string>();
        ILookup<Guid, PagoPaInstallment>? plans = null;
        if (withDetails && rows.Count > 0)
        {
            var configIds = rows.Select(r => r.ConfigId).Distinct().ToList();
            var rowIds = rows.Select(r => r.Id).ToList();
            creditors = (await configs.ListAsync(c => configIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.CreditorFiscalCode);
            plans = (await installments.ListAsync(i => rowIds.Contains(i.DebtPositionId), cancellationToken).ConfigureAwait(false))
                .OrderBy(i => i.InstallmentNumber)
                .ToLookup(i => i.DebtPositionId);
        }

        return rows.ToDictionary(r => r.Id, r => Build(r, numbers, withDetails, creditors, plans));
    }

    private PagoPaDebtPositionDto Build(
        PagoPaDebtPosition row,
        Dictionary<Guid, string> numbers,
        bool withDetails,
        Dictionary<Guid, string> creditors,
        ILookup<Guid, PagoPaInstallment>? plans)
    {
        var dto = mapper.Map<PagoPaDebtPositionDto>(row) with
        {
            InvoiceNumber = row.InvoiceId is { } invoiceId && numbers.TryGetValue(invoiceId, out var number) ? number : null,
        };
        var creditor = creditors.GetValueOrDefault(row.ConfigId);
        var qr = creditor is null ? null : PagoPaNotices.QrPayload(row.NoticeNumber, creditor, row.AmountCents);
        IReadOnlyList<PagoPaInstallmentDto> plan = plans is null ? [] : [.. plans[row.Id].Select(mapper.Map<PagoPaInstallmentDto>)];
        return withDetails ? dto with { QrPayload = qr, Installments = plan } : dto;
    }

    private async Task<PagoPaDebtPositionDto> PresentOneAsync(PagoPaDebtPosition row, bool withDetails, CancellationToken cancellationToken)
    {
        var presented = await PresentManyAsync([row], withDetails, cancellationToken).ConfigureAwait(false);
        return presented[row.Id];
    }
}
