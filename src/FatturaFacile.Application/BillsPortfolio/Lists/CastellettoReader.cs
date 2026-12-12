// <copyright file="CastellettoReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>
/// The castelletto (Laravel "CastellettoService"): the ceiling is kept on the bank account, the utilisation is derived from the open
/// items of the lists with the bank.
/// </summary>
/// <param name="banks">The bank accounts.</param>
/// <param name="lists">The lists.</param>
/// <param name="items">The list items.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CastellettoReader(
    IRepository<BankAccount> banks,
    IRepository<BillDiscountList> lists,
    IRepository<BillDiscountListItem> items,
    IMapper mapper)
{
    /// <summary>Gets the percentage used of a ceiling, one decimal.</summary>
    /// <param name="used">What is used.</param>
    /// <param name="ceiling">The ceiling.</param>
    /// <returns>The percentage, zero without a ceiling.</returns>
    public static decimal Percentage(decimal used, decimal ceiling) =>
        ceiling > 0m ? Math.Round(used * 100m / ceiling, 1, MidpointRounding.AwayFromZero) : 0m;

    /// <summary>Finds a bank account.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The account does not exist.</exception>
    public async Task<BankAccount> BankAsync(Guid id, CancellationToken cancellationToken) =>
        await banks.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.BankAccountNotFound();

    /// <summary>Gets what the open effects of the lists presented to the bank draw.</summary>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount.</returns>
    public async Task<decimal> UsedAsync(Guid bankAccountId, CancellationToken cancellationToken)
    {
        var drawing = await lists.ListAsync(
            l => l.BankAccountId == bankAccountId && !l.Discarded && (l.Status == ListStatuses.Presented || l.Status == ListStatuses.Credited),
            cancellationToken).ConfigureAwait(false);
        var ids = drawing.Select(l => l.Id).ToList();
        var open = await items.ListAsync(
            i => ids.Contains(i.BillDiscountListId) && i.Status == ListItemStatuses.Open && i.ReleasedAt == null,
            cancellationToken).ConfigureAwait(false);
        return open.Sum(i => i.ExposureAmount);
    }

    /// <summary>Gets the castelletto of an account, optionally with an amount on top.</summary>
    /// <param name="bank">The account.</param>
    /// <param name="extra">The amount on top.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The castelletto.</returns>
    public Task<CastellettoDto> SnapshotAsync(BankAccount bank, decimal extra, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bank);
        return SnapshotCoreAsync(bank, extra, cancellationToken);
    }

    /// <summary>Gets the castelletto of every bank account of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The castelletti, by bank name.</returns>
    public async Task<IReadOnlyList<CastellettoDto>> AllAsync(CancellationToken cancellationToken)
    {
        var accounts = await banks.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        List<CastellettoDto> rows = [];
        foreach (var bank in accounts.OrderBy(a => a.BankName, StringComparer.Ordinal).ThenBy(a => a.Iban, StringComparer.Ordinal))
        {
            rows.Add(await SnapshotAsync(bank, 0m, cancellationToken).ConfigureAwait(false));
        }

        return rows;
    }

    private async Task<CastellettoDto> SnapshotCoreAsync(BankAccount bank, decimal extra, CancellationToken cancellationToken)
    {
        var used = await UsedAsync(bank.Id, cancellationToken).ConfigureAwait(false) + extra;
        var percentage = Percentage(used, bank.CastellettoCeiling);
        return mapper.Map<CastellettoDto>(bank) with
        {
            UsedAmount = used,
            AvailableAmount = Math.Max(0m, bank.CastellettoCeiling - used),
            UtilizationPercentage = percentage,
            TrafficLight = CastellettoLights.ForPercentage(percentage),
        };
    }
}
