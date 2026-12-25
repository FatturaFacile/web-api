// <copyright file="ReverseIntercompanyTransactionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ReverseIntercompanyTransactionCommand"/>.
/// </summary>
/// <param name="access">The transaction access.</param>
/// <param name="mirror">The mirroring.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ReverseIntercompanyTransactionCommandHandler(
    IntercompanyTransactionAccess access,
    IntercompanyMirrorService mirror,
    IntercompanyPresenter presenter)
    : IRequestHandler<ReverseIntercompanyTransactionCommand, IntercompanyTransactionDto>
{
    /// <inheritdoc />
    public Task<IntercompanyTransactionDto> Handle(ReverseIntercompanyTransactionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyTransactionDto> HandleCoreAsync(ReverseIntercompanyTransactionCommand request, CancellationToken cancellationToken)
    {
        var (link, _) = await access.GetAsync(request.Id, request.ExpectedVersion, cancellationToken).ConfigureAwait(false);
        await mirror.ReverseAsync(link, request.Reason!.Trim(), cancellationToken).ConfigureAwait(false);
        return await presenter.TransactionAsync(link, cancellationToken).ConfigureAwait(false);
    }
}
