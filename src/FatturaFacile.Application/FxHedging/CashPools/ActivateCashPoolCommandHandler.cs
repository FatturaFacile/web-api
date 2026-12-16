// <copyright file="ActivateCashPoolCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>
/// Handles <see cref="ActivateCashPoolCommand"/> (Laravel "CashPoolService::activate"): a pool needs an active participant, and with the "block"
/// enforcement every participant rate must be inside the safe harbour. Every breach and every missing rate is written to the audit trail.
/// </summary>
/// <param name="reader">The pool reader.</param>
/// <param name="pools">The pools.</param>
/// <param name="compliance">The compliance of the participants.</param>
/// <param name="checker">The safe harbour checker.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ActivateCashPoolCommandHandler(
    CashPoolReader reader,
    IRepository<FxCashPool> pools,
    FxPoolCompliance compliance,
    FxSafeHarbourChecker checker,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IMapper mapper) : IRequestHandler<ActivateCashPoolCommand, ActivateCashPoolResultDto>
{
    private const string SubjectType = "cash_pool_participant";

    /// <inheritdoc/>
    public Task<ActivateCashPoolResultDto> Handle(ActivateCashPoolCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ActivateCashPoolResultDto> HandleCoreAsync(ActivateCashPoolCommand request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (pool.Status is not (FxPoolStatuses.Draft or FxPoolStatuses.Suspended))
        {
            throw FxHedgingErrors.PoolNotActivatable(pool.Status);
        }

        var participants = await reader.ParticipantsAsync(pool.Id, activeOnly: true, cancellationToken).ConfigureAwait(false);
        if (participants.Count == 0)
        {
            throw FxHedgingErrors.PoolWithoutParticipants();
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        var rows = await compliance.EvaluateAsync(pool, participants, today, cancellationToken).ConfigureAwait(false);
        var breaches = rows.Values.Count(r => string.Equals(r.Status, FxSafeHarbourStatuses.Breach, StringComparison.Ordinal));
        var block = string.Equals(pool.SafeHarbourEnforcement, FxSafeHarbourEnforcements.Block, StringComparison.Ordinal) && breaches > 0;
        foreach (var participant in participants)
        {
            var row = rows[participant.Id];
            await RecordAsync(pool, participant, "lending", row.Lending, block, cancellationToken).ConfigureAwait(false);
            await RecordAsync(pool, participant, "borrowing", row.Borrowing, block, cancellationToken).ConfigureAwait(false);
        }

        if (block)
        {
            // The audit trail of the refusal stays: the findings are saved before the activation is refused.
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw FxHedgingErrors.SafeHarbourBreachBlocked(breaches);
        }

        pool.Status = FxPoolStatuses.Active;
        pools.Update(pool);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ActivateCashPoolResultDto
        {
            Pool = mapper.Map<CashPoolDto>(pool),
            Compliance = rows.ToDictionary(
                p => p.Key.ToString(),
                p => new ParticipantComplianceDto
                {
                    Status = p.Value.Status,
                    Lending = p.Value.Lending is { } lending ? mapper.Map<SafeHarbourVerdictDto>(lending) : null,
                    Borrowing = p.Value.Borrowing is { } borrowing ? mapper.Map<SafeHarbourVerdictDto>(borrowing) : null,
                },
                StringComparer.Ordinal),
        };
    }

    private async Task RecordAsync(
        FxCashPool pool,
        FxCashPoolParticipant participant,
        string leg,
        Accounting.FxSafeHarbourVerdict? verdict,
        bool blocked,
        CancellationToken cancellationToken)
    {
        if (verdict is null)
        {
            return;
        }

        var detail = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["pool_id"] = pool.Id,
            ["leg"] = leg,
            ["event"] = "activation",
        };
        _ = await checker.RecordAsync(SubjectType, participant.Id, verdict, blocked, detail, cancellationToken).ConfigureAwait(false);
    }
}
