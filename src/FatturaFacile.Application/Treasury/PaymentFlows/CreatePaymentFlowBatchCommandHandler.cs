// <copyright file="CreatePaymentFlowBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>Handles <see cref="CreatePaymentFlowBatchCommand"/>: the batch follows the approval, export and confirmation routes.</summary>
/// <param name="preparer">The preparer.</param>
/// <param name="factory">The payment batch factory.</param>
/// <param name="renderer">The pain.001 renderer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePaymentFlowBatchCommandHandler(
    PaymentFlowPreparer preparer,
    PaymentBatchFactory factory,
    PaymentBatchXmlRenderer renderer,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePaymentFlowBatchCommand, PaymentBatchDto>
{
    /// <inheritdoc/>
    public Task<PaymentBatchDto> Handle(CreatePaymentFlowBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchDto> HandleCoreAsync(CreatePaymentFlowBatchCommand command, CancellationToken cancellationToken)
    {
        var prepared = await preparer.PrepareAsync(command, cancellationToken).ConfigureAwait(false);
        var created = await factory.CreateAsync(prepared.Draft, prepared.Lines, cancellationToken).ConfigureAwait(false);
        var xml = await renderer.RenderAsync(created.Batch, created.Lines, prepared.Account, "MSG-CHECK", cancellationToken).ConfigureAwait(false);
        PaymentFlowXmlDecorator.EnsureSchema(xml);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PaymentBatchPresenter.Present(created.Batch, created.Lines);
    }
}
