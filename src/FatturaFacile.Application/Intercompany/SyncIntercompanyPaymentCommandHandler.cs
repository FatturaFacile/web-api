// <copyright file="SyncIntercompanyPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="SyncIntercompanyPaymentCommand"/>.
/// </summary>
/// <param name="access">The transaction access.</param>
/// <param name="payments">The payment sync.</param>
/// <param name="presenter">The presenter.</param>
public sealed class SyncIntercompanyPaymentCommandHandler(
    IntercompanyTransactionAccess access,
    IntercompanyPaymentSync payments,
    IntercompanyPresenter presenter)
    : IRequestHandler<SyncIntercompanyPaymentCommand, IntercompanyTransactionDto>
{
    /// <inheritdoc />
    public Task<IntercompanyTransactionDto> Handle(SyncIntercompanyPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyTransactionDto> HandleCoreAsync(SyncIntercompanyPaymentCommand request, CancellationToken cancellationToken)
    {
        var (link, group) = await access.GetAsync(request.Id, request.ExpectedVersion, cancellationToken).ConfigureAwait(false);
        await payments.SyncAsync(group, link, enforceSetting: false, cancellationToken).ConfigureAwait(false);
        return await presenter.TransactionAsync(link, cancellationToken).ConfigureAwait(false);
    }
}
