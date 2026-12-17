// <copyright file="ConfirmOperationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="ConfirmOperationCommand"/>: absorbs labour and overhead and backflushes the components.</summary>
/// <param name="store">The store.</param>
/// <param name="operations">The operations.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="recorder">The recorder.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ConfirmOperationCommandHandler(
    ProductionOrderStore store,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionOperationConfirmation> confirmations,
    ProductionConfirmationRecorder recorder,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<ConfirmOperationCommand, ConfirmationOutcomeDto>
{
    /// <inheritdoc/>
    public Task<ConfirmationOutcomeDto> Handle(ConfirmOperationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ProductionConfirmationInput Input(ConfirmOperationCommand request) => new()
    {
        SetupMinutes = request.SetupMinutes.Value ?? 0m,
        RunMinutes = request.RunMinutes.Value ?? 0m,
        LaborMinutes = request.LaborMinutes.Value,
        DowntimeMinutes = request.DowntimeMinutes.Value ?? 0m,
        GoodQuantity = request.GoodQuantity.Value ?? 0m,
        ScrapQuantity = request.ScrapQuantity.Value ?? 0m,
        ScrapReason = request.ScrapReason.Value,
        IsFinal = request.IsFinal.Value == true,
        PostingDate = request.PostingDate.Value,
        PostingUuid = request.OperationPostingUuid.Value,
    };

    private async Task<ConfirmationOutcomeDto> HandleCoreAsync(ConfirmOperationCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var operation = await operations.GetByIdAsync(request.OperationId, cancellationToken).ConfigureAwait(false);
        if (operation is null || operation.ProductionOrderId != order.Id)
        {
            throw ProductionOrderErrors.OperationNotFound();
        }

        if (await ReplayAsync(request.OperationPostingUuid.Value, operation.Id, cancellationToken).ConfigureAwait(false) is { } earlier)
        {
            return new ConfirmationOutcomeDto(mapper.Map<OperationConfirmationDto>(earlier), Created: false);
        }

        var confirmation = await recorder.RecordAsync(order, operation, Input(request), cancellationToken).ConfigureAwait(false);
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ConfirmationOutcomeDto(mapper.Map<OperationConfirmationDto>(confirmation), Created: true);
    }

    private async Task<ProductionOperationConfirmation?> ReplayAsync(Guid? postingUuid, Guid operationId, CancellationToken cancellationToken)
    {
        if (postingUuid is null)
        {
            return null;
        }

        var found = await confirmations.ListAsync(c => c.PostingUuid == postingUuid, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 || found[0].ProductionOrderOperationId == operationId
            ? found.FirstOrDefault()
            : throw ProductionOrderErrors.PostingUuidReused();
    }
}
