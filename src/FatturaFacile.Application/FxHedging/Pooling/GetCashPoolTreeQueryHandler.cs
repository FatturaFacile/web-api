// <copyright file="GetCashPoolTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Handles <see cref="GetCashPoolTreeQuery"/> (Laravel "CashPoolService::tree").</summary>
/// <param name="reader">The pool reader.</param>
/// <param name="compliance">The compliance of the participants.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCashPoolTreeQueryHandler(CashPoolReader reader, FxPoolCompliance compliance, IDateTimeProvider clock, IMapper mapper)
    : IRequestHandler<GetCashPoolTreeQuery, CashPoolTreeDto>
{
    /// <inheritdoc/>
    public Task<CashPoolTreeDto> Handle(GetCashPoolTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CashPoolTreeDto> HandleCoreAsync(GetCashPoolTreeQuery request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.PoolId, cancellationToken).ConfigureAwait(false);
        var date = FxQueryValues.Day(request.AsOf) ?? DateOnly.FromDateTime(clock.UtcNow);
        var participants = await reader.ParticipantsAsync(pool.Id, activeOnly: false, cancellationToken).ConfigureAwait(false);
        var accounts = await reader.AccountsAsync([pool.HeaderMasterAccountId, .. participants.Select(p => p.SubsidiaryBankAccountId)], cancellationToken).ConfigureAwait(false);
        var companies = await reader.CompaniesAsync([pool.GroupHoldingCompanyId, .. participants.Select(p => p.SubsidiaryCompanyId)], cancellationToken).ConfigureAwait(false);
        var statuses = await compliance.EvaluateAsync(pool, participants, date, cancellationToken).ConfigureAwait(false);
        var children = new List<TreeNodeDto>();
        var total = 0m;
        var breaches = 0;
        foreach (var participant in participants)
        {
            var account = accounts.GetValueOrDefault(participant.SubsidiaryBankAccountId);
            var row = statuses[participant.Id];
            total += account?.CurrentBalance ?? 0m;
            breaches += string.Equals(row.Status, FxSafeHarbourStatuses.Breach, StringComparison.Ordinal) ? 1 : 0;
            children.Add(new TreeNodeDto
            {
                ParticipantId = participant.Id,
                CompanyId = participant.SubsidiaryCompanyId,
                CompanyName = companies.GetValueOrDefault(participant.SubsidiaryCompanyId)?.LegalName,
                Jurisdiction = participant.Jurisdiction,
                BankAccountId = participant.SubsidiaryBankAccountId,
                Iban = account?.Iban,
                BankName = account?.BankName,
                Balance = FxFormat.Money(account?.CurrentBalance ?? 0m),
                IntercompanyBalance = await reader.IntercompanyBalanceAsync(participant.Id, date, cancellationToken).ConfigureAwait(false),
                TargetFloor = participant.TargetFloor,
                TargetCeiling = participant.TargetCeiling,
                IsActive = participant.IsActive,
                SafeHarbour = mapper.Map<ParticipantComplianceDto>(row),
            });
        }

        var master = accounts.GetValueOrDefault(pool.HeaderMasterAccountId);
        var holding = companies.GetValueOrDefault(pool.GroupHoldingCompanyId);
        var masterBalance = master?.CurrentBalance ?? 0m;
        return new CashPoolTreeDto
        {
            Pool = new TreePoolDto
            {
                Id = pool.Id,
                PoolCode = pool.PoolCode,
                PoolName = pool.PoolName,
                Currency = pool.Currency,
                Status = pool.Status,
                PoolingType = pool.PoolingType,
                TargetBalanceAmount = pool.TargetBalanceAmount,
                DayCountConvention = pool.DayCountConvention,
                SafeHarbourEnforcement = pool.SafeHarbourEnforcement,
                LendingRate = FxRateRule.Parse(pool.LendingRateRule).Effective(),
                BorrowingRate = FxRateRule.Parse(pool.BorrowingRateRule).Effective(),
            },
            AsOf = date,
            Root = new TreeRootDto
            {
                CompanyId = pool.GroupHoldingCompanyId,
                CompanyName = holding?.LegalName,
                Jurisdiction = holding?.Country.ToUpperInvariant(),
                BankAccountId = pool.HeaderMasterAccountId,
                Iban = master?.Iban,
                BankName = master?.BankName,
                Balance = FxFormat.Money(masterBalance),
                Children = children,
            },
            Totals = new TreeTotalsDto
            {
                ParticipantsBalance = FxFormat.Money(total),
                PoolBalance = FxFormat.Money(total + masterBalance),
                SafeHarbourBreaches = breaches,
            },
        };
    }
}
