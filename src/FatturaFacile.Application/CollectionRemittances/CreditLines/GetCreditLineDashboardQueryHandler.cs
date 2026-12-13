// <copyright file="GetCreditLineDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>Handles <see cref="GetCreditLineDashboardQuery"/>.</summary>
/// <param name="lines">The credit lines.</param>
/// <param name="batches">The remittances.</param>
/// <param name="accounts">The bank accounts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCreditLineDashboardQueryHandler(
    IRepository<BankCreditLine> lines,
    IRepository<CollectionRemittanceBatch> batches,
    IRepository<BankAccount> accounts,
    IMapper mapper) : IRequestHandler<GetCreditLineDashboardQuery, IReadOnlyList<CreditLineBankDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CreditLineBankDto>> Handle(GetCreditLineDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CreditLineBankDto>> HandleCoreAsync(GetCreditLineDashboardQuery request, CancellationToken cancellationToken)
    {
        var active = await lines.ListAsync(l => l.IsActive, cancellationToken).ConfigureAwait(false);
        if (request.BankAccountId is { Length: > 0 } wanted)
        {
            var only = Guid.TryParse(wanted, out var parsed) ? parsed : Guid.Empty;
            active = [.. active.Where(l => l.CompanyBankAccountId == only)];
        }

        var ids = active.Select(l => l.CompanyBankAccountId).Distinct().ToList();
        var banks = (await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var statuses = CollectionBatchStatuses.Active.ToList();
        var holding = (await batches.ListAsync(b => statuses.Contains(b.Status) && ids.Contains(b.CompanyBankAccountId), cancellationToken).ConfigureAwait(false))
            .OrderByDescending(b => b.BatchNumber)
            .ToLookup(b => b.CompanyBankAccountId);

        List<CreditLineBankDto> result = [];
        foreach (var id in ids.Order())
        {
            var bank = banks.GetValueOrDefault(id);
            var entries = mapper.Map<List<CreditLineDto>>(active.Where(l => l.CompanyBankAccountId == id).OrderBy(l => l.FacilityType, StringComparer.Ordinal));
            var worst = TrafficLights.Worst([.. entries.Select(e => e.TrafficLight)]);
            result.Add(new CreditLineBankDto(id, bank?.BankName, bank?.Iban, bank?.Currency, entries, worst, mapper.Map<List<ActiveBatchDto>>(holding[id])));
        }

        return result;
    }
}
