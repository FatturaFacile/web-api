// <copyright file="AddParticipantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>
/// Handles <see cref="AddParticipantCommand"/> (Laravel "CashPoolService::addParticipant"): the subsidiary and its account must exist, the account must be
/// in the currency of the pool, it cannot be the master account or already take part in the pool, and the band must be ordered.
/// </summary>
/// <param name="reader">The pool reader.</param>
/// <param name="participants">The participants.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AddParticipantCommandHandler(CashPoolReader reader, IRepository<FxCashPoolParticipant> participants, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<AddParticipantCommand, ParticipantDto>
{
    /// <inheritdoc/>
    public Task<ParticipantDto> Handle(AddParticipantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ParticipantDto> HandleCoreAsync(AddParticipantCommand request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.PoolId, cancellationToken).ConfigureAwait(false);
        var companyId = request.SubsidiaryCompanyId.Value!.Value;
        var accountId = request.SubsidiaryBankAccountId.Value!.Value;
        var company = (await reader.CompaniesAsync([companyId], cancellationToken).ConfigureAwait(false)).GetValueOrDefault(companyId) ?? throw FxHedgingErrors.CompanyNotFound();
        var account = (await reader.AccountsAsync([accountId], cancellationToken).ConfigureAwait(false)).GetValueOrDefault(accountId) ?? throw FxHedgingErrors.BankAccountNotFound();
        var currency = account.Currency.ToUpperInvariant();
        if (!string.Equals(currency, pool.Currency, StringComparison.Ordinal))
        {
            throw FxHedgingErrors.ParticipantCurrencyMismatch(pool.Currency, currency);
        }

        if (accountId == pool.HeaderMasterAccountId)
        {
            throw FxHedgingErrors.ParticipantIsMasterAccount();
        }

        if (await participants.AnyAsync(p => p.PoolId == pool.Id && p.SubsidiaryBankAccountId == accountId, cancellationToken).ConfigureAwait(false))
        {
            throw FxHedgingErrors.ParticipantAlreadyInPool();
        }

        var floor = request.TargetFloor.Value;
        var ceiling = request.TargetCeiling.Value;
        if (floor is { } low && ceiling is { } high && low > high)
        {
            throw FxHedgingErrors.ParticipantBandInvalid();
        }

        var participant = new FxCashPoolParticipant
        {
            PoolId = pool.Id,
            SubsidiaryCompanyId = companyId,
            SubsidiaryBankAccountId = accountId,
            IntercompanyCurrentAccountId = request.IntercompanyCurrentAccountId.Value,
            Jurisdiction = (request.Jurisdiction.Value ?? company.Country).ToUpperInvariant(),
            TargetFloor = floor is null ? null : FxFormat.Money(floor.Value),
            TargetCeiling = ceiling is null ? null : FxFormat.Money(ceiling.Value),
            IsActive = request.IsActive.Value ?? true,
        };
        await participants.AddAsync(participant, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ParticipantDto>(participant);
    }
}
