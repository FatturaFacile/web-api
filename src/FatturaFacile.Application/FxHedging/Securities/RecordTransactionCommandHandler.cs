// <copyright file="RecordTransactionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Handles <see cref="RecordTransactionCommand"/>.</summary>
/// <param name="recorder">The securities ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RecordTransactionCommandHandler(SecurityTransactionRecorder recorder, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<RecordTransactionCommand, RecordTransactionResultDto>
{
    /// <inheritdoc/>
    public Task<RecordTransactionResultDto> Handle(RecordTransactionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecordTransactionResultDto> HandleCoreAsync(RecordTransactionCommand request, CancellationToken cancellationToken)
    {
        var movement = new SecurityMovement(
            request.HoldingId,
            request.TransactionType.Value!,
            request.TradeDate.Value!.Value,
            request.Quantity.Value,
            request.Price.Value,
            request.Amount.Value,
            request.Fees.Value ?? 0m,
            request.AccruedInterest.Value ?? 0m,
            request.WithholdingTax.Value,
            request.Notes.Value);
        var (transaction, holding) = await recorder.RecordAsync(movement, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RecordTransactionResultDto { Transaction = mapper.Map<TransactionDto>(transaction), Holding = mapper.Map<HoldingDto>(holding) };
    }
}
