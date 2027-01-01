// <copyright file="RtiCustodyHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using MediatR;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Custody movements, balances, statements and deposits.</summary>
/// <param name="movements">Custody movements of the company.</param>
/// <param name="balances">Custody balances of the company.</param>
/// <param name="deposits">Deposit ledger of the company.</param>
/// <param name="executor">Runs the queries.</param>
/// <param name="custody">Posts the custody movements.</param>
/// <param name="billing">Raises the billings.</param>
/// <param name="statements">Builds the statements.</param>
/// <param name="views">Builds the read models.</param>
[method: System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected dependencies.")]
public sealed class RtiCustodyHandlers(
    IRepository<RtiCustodyMovement> movements,
    IRepository<RtiCustodyBalance> balances,
    IRepository<RtiDepositEntry> deposits,
    IQueryExecutor executor,
    RtiCustodyService custody,
    RtiBillingService billing,
    RtiStatementService statements,
    RtiViews views)
    : IRequestHandler<DispatchRtiCommand, IReadOnlyList<RtiMovementDto>>,
    IRequestHandler<ReturnRtiCommand, IReadOnlyList<RtiMovementDto>>,
    IRequestHandler<TransferRtiCommand, IReadOnlyList<RtiMovementDto>>,
    IRequestHandler<DeclareRtiLostCommand, RtiLostResultDto>,
    IRequestHandler<AdjustRtiPoolCommand, RtiMovementDto>,
    IRequestHandler<ListRtiMovementsQuery, GridPagedResult<RtiMovementDto>>,
    IRequestHandler<GetRtiMovementQuery, RtiMovementDto>,
    IRequestHandler<ListRtiBalancesQuery, GridPagedResult<RtiBalanceDto>>,
    IRequestHandler<GetRtiStatementQuery, RtiStatementResultDto>,
    IRequestHandler<SendRtiStatementCommand, RtiStatementSentDto>,
    IRequestHandler<ListRtiDepositsQuery, GridPagedResult<RtiDepositEntryDto>>,
    IRequestHandler<GetRtiDepositBalancesQuery, IReadOnlyList<RtiDepositBalanceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RtiMovementDto>> Handle(DispatchRtiCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<RtiMovementDto>> Handle(ReturnRtiCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<RtiMovementDto>> Handle(TransferRtiCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiLostResultDto> Handle(DeclareRtiLostCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiMovementDto> Handle(AdjustRtiPoolCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<RtiMovementDto>> Handle(ListRtiMovementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = movements.Query();
        if (!string.IsNullOrEmpty(request.MovementType))
        {
            query = query.Where(m => m.MovementType == request.MovementType);
        }

        if (request.ContainerTypeId is { } typeId)
        {
            query = query.Where(m => m.ContainerTypeId == typeId);
        }

        if (!string.IsNullOrEmpty(request.CounterpartyType))
        {
            query = query.Where(m => m.CounterpartyType == request.CounterpartyType);
        }

        if (request.CounterpartyId is { } party)
        {
            query = query.Where(m => m.CounterpartyId == party);
        }

        if (request.UnitId is { } unit)
        {
            query = query.Where(m => m.UnitId == unit);
        }

        if (request.OpenOnly == true)
        {
            query = query.Where(m => !m.IsFullyClosed);
        }

        if (request.From is { } from)
        {
            query = query.Where(m => m.MovementDate >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(m => m.MovementDate <= to);
        }

        return views.PageAsync(query.OrderByDescending(m => m.MovementDate).ThenByDescending(m => m.MovementNumber), request.Page, request.PerPage, RtiMovementDto.From, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiMovementDto> Handle(GetRtiMovementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<RtiBalanceDto>> Handle(ListRtiBalancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = balances.Query();
        if (!string.IsNullOrEmpty(request.CounterpartyType))
        {
            query = query.Where(b => b.CounterpartyType == request.CounterpartyType);
        }

        if (request.CounterpartyId is { } party)
        {
            query = query.Where(b => b.CounterpartyId == party);
        }

        if (request.ContainerTypeId is { } typeId)
        {
            query = query.Where(b => b.ContainerTypeId == typeId);
        }

        return views.PageAsync(query.OrderBy(b => b.CounterpartyId).ThenBy(b => b.ContainerTypeId), request.Page, request.PerPage, RtiBalanceDto.From, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiStatementResultDto> Handle(GetRtiStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiStatementSentDto> Handle(SendRtiStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return statements.SendAsync(request.CounterpartyType, request.CounterpartyId, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<RtiDepositEntryDto>> Handle(ListRtiDepositsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = deposits.Query();
        if (!string.IsNullOrEmpty(request.CounterpartyType))
        {
            query = query.Where(e => e.CounterpartyType == request.CounterpartyType);
        }

        if (request.CounterpartyId is { } party)
        {
            query = query.Where(e => e.CounterpartyId == party);
        }

        if (!string.IsNullOrEmpty(request.EntryType))
        {
            query = query.Where(e => e.EntryType == request.EntryType);
        }

        if (request.ContainerTypeId is { } typeId)
        {
            query = query.Where(e => e.ContainerTypeId == typeId);
        }

        if (request.From is { } from)
        {
            query = query.Where(e => e.EntryDate >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(e => e.EntryDate <= to);
        }

        return views.PageAsync(query.OrderByDescending(e => e.EntryDate).ThenByDescending(e => e.EntryNumber), request.Page, request.PerPage, RtiDepositEntryDto.From, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<RtiDepositBalanceDto>> Handle(GetRtiDepositBalancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<RtiMovementDto> Views(IReadOnlyList<RtiCustodyMovement> rows) => [.. rows.Select(RtiMovementDto.From)];

    private static RtiDepositBalanceDto Balance(List<RtiDepositEntry> entries)
    {
        var first = entries[0];
        var (chargedQuantity, chargedAmount) = Totals(entries, RtiVocabulary.Charge);
        var (refundedQuantity, refundedAmount) = Totals(entries, RtiVocabulary.Refund);
        var (forfeitedQuantity, forfeitedAmount) = Totals(entries, RtiVocabulary.Forfeit);
        return new RtiDepositBalanceDto(
            first.CounterpartyType,
            first.CounterpartyId,
            first.ContainerTypeId,
            first.Currency,
            chargedQuantity,
            chargedAmount,
            refundedQuantity,
            refundedAmount,
            forfeitedQuantity,
            forfeitedAmount,
            chargedQuantity - refundedQuantity - forfeitedQuantity,
            chargedAmount - refundedAmount - forfeitedAmount);
    }

    private static (decimal Quantity, decimal Amount) Totals(List<RtiDepositEntry> entries, string kind)
    {
        var matching = entries.Where(e => string.Equals(e.EntryType, kind, StringComparison.Ordinal)).ToList();
        return (matching.Sum(e => e.Quantity), matching.Sum(e => e.Amount));
    }

    private async Task<IReadOnlyList<RtiMovementDto>> HandleCoreAsync(DispatchRtiCommand request, CancellationToken cancellationToken) =>
        Views(await custody.DispatchAsync(request.Input, cancellationToken).ConfigureAwait(false));

    private async Task<IReadOnlyList<RtiMovementDto>> HandleCoreAsync(ReturnRtiCommand request, CancellationToken cancellationToken) =>
        Views(await custody.ReturnAsync(request.Input, cancellationToken).ConfigureAwait(false));

    private async Task<IReadOnlyList<RtiMovementDto>> HandleCoreAsync(TransferRtiCommand request, CancellationToken cancellationToken) =>
        Views(await custody.TransferAsync(request.Input, cancellationToken).ConfigureAwait(false));

    private async Task<RtiLostResultDto> HandleCoreAsync(DeclareRtiLostCommand request, CancellationToken cancellationToken)
    {
        var lost = await custody.DeclareLostAsync(request.Input, cancellationToken).ConfigureAwait(false);
        var billings = await billing.BuyoutAsync(lost, cancellationToken).ConfigureAwait(false);
        return new RtiLostResultDto(Views(lost), billings);
    }

    private async Task<RtiMovementDto> HandleCoreAsync(AdjustRtiPoolCommand request, CancellationToken cancellationToken) =>
        RtiMovementDto.From(await custody.AdjustAsync(request.Input, cancellationToken).ConfigureAwait(false));

    private async Task<RtiMovementDto> HandleCoreAsync(GetRtiMovementQuery request, CancellationToken cancellationToken)
    {
        var movement = await movements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("MOVEMENT_NOT_FOUND");
        return RtiMovementDto.From(movement);
    }

    private async Task<RtiStatementResultDto> HandleCoreAsync(GetRtiStatementQuery request, CancellationToken cancellationToken)
    {
        var statement = await statements.BuildAsync(request.CounterpartyType, request.CounterpartyId, cancellationToken).ConfigureAwait(false);
        var pdf = request.AsPdf ? (ReadOnlyMemory<byte>?)await statements.PdfAsync(statement, cancellationToken).ConfigureAwait(false) : null;
        return new RtiStatementResultDto(statement, pdf);
    }

    private async Task<IReadOnlyList<RtiDepositBalanceDto>> HandleCoreAsync(GetRtiDepositBalancesQuery request, CancellationToken cancellationToken)
    {
        var query = deposits.Query();
        if (!string.IsNullOrEmpty(request.CounterpartyType))
        {
            query = query.Where(e => e.CounterpartyType == request.CounterpartyType);
        }

        if (request.CounterpartyId is { } party)
        {
            query = query.Where(e => e.CounterpartyId == party);
        }

        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        var open = rows.GroupBy(e => (e.CounterpartyType, e.CounterpartyId, e.ContainerTypeId, e.Currency)).Select(g => Balance([.. g]));
        return [.. open.OrderBy(b => b.CounterpartyId).ThenBy(b => b.RtiContainerTypeId)];
    }
}
