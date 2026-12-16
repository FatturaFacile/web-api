// <copyright file="GetScalarStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Handles <see cref="GetScalarStatementQuery"/> (Laravel "CashPoolController::scalarStatement").</summary>
/// <param name="reader">The pool reader.</param>
/// <param name="builder">The statement builder.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetScalarStatementQueryHandler(CashPoolReader reader, FxScalarStatementBuilder builder, IMapper mapper)
    : IRequestHandler<GetScalarStatementQuery, IReadOnlyList<ScalarStatementDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ScalarStatementDto>> Handle(GetScalarStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<FxCashPoolParticipant>> ParticipantsAsync(FxCashPool pool, string? participantId, CancellationToken cancellationToken)
    {
        var one = string.IsNullOrWhiteSpace(participantId)
            ? null
            : await reader.FindParticipantAsync(pool.Id, Guid.Parse(participantId), cancellationToken).ConfigureAwait(false);
        return one is null ? await reader.ParticipantsAsync(pool.Id, activeOnly: false, cancellationToken).ConfigureAwait(false) : [one];
    }

    private async Task<IReadOnlyList<ScalarStatementDto>> HandleCoreAsync(GetScalarStatementQuery request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.PoolId, cancellationToken).ConfigureAwait(false);
        var from = FxQueryValues.Day(request.From)!.Value;
        var to = FxQueryValues.Day(request.To)!.Value;
        var participants = await ParticipantsAsync(pool, request.ParticipantId, cancellationToken).ConfigureAwait(false);
        var statements = new List<ScalarStatementDto>();
        foreach (var participant in participants)
        {
            var statement = await builder.BuildAsync(pool, participant, from, to, cancellationToken).ConfigureAwait(false);
            statements.Add(new ScalarStatementDto
            {
                PoolId = pool.Id,
                ParticipantId = participant.Id,
                PeriodStart = from,
                PeriodEnd = to,
                Currency = pool.Currency,
                DayCountConvention = pool.DayCountConvention,
                CreditRate = statement.CreditRate,
                DebitRate = statement.DebitRate,
                OpeningBalance = statement.OpeningBalance,
                Movements = [.. statement.Movements.Select(mapper.Map<ScalarMovementDto>)],
                Intervals = [.. statement.Result.Intervals.Select(mapper.Map<ScalarIntervalDto>)],
                CreditorNumbers = statement.Result.CreditorNumbers,
                DebtorNumbers = statement.Result.DebtorNumbers,
                CreditInterest = statement.Result.CreditInterest,
                DebitInterest = statement.Result.DebitInterest,
                NetInterest = statement.Result.NetInterest,
                ClosingBalance = statement.Result.ClosingBalance,
            });
        }

        return statements;
    }
}
