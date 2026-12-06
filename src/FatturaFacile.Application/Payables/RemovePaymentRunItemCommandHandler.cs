// <copyright file="RemovePaymentRunItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Takes an invoice out of a draft run and works the run out again (Laravel "PaymentRunService::removeItem").
/// </summary>
/// <param name="editor">The run editor.</param>
/// <param name="presenter">The run presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemovePaymentRunItemCommandHandler(
    PaymentRunEditor editor,
    PaymentRunPresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemovePaymentRunItemCommand, PaymentRunDto>
{
    /// <inheritdoc />
    public Task<PaymentRunDto> Handle(RemovePaymentRunItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentRunDto> HandleCoreAsync(RemovePaymentRunItemCommand request, CancellationToken cancellationToken)
    {
        var run = await editor.RemoveItemAsync(request.Id, request.ItemId, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.ToDtoAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
