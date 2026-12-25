// <copyright file="MirrorIntercompanyTransactionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="MirrorIntercompanyTransactionCommand"/>.
/// </summary>
/// <param name="access">The transaction access.</param>
/// <param name="mirror">The mirroring.</param>
/// <param name="presenter">The presenter.</param>
public sealed class MirrorIntercompanyTransactionCommandHandler(
    IntercompanyTransactionAccess access,
    IntercompanyMirrorService mirror,
    IntercompanyPresenter presenter)
    : IRequestHandler<MirrorIntercompanyTransactionCommand, IntercompanyTransactionDto>
{
    /// <inheritdoc />
    public Task<IntercompanyTransactionDto> Handle(MirrorIntercompanyTransactionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyTransactionDto> HandleCoreAsync(MirrorIntercompanyTransactionCommand request, CancellationToken cancellationToken)
    {
        var (link, group) = await access.GetAsync(request.Id, request.ExpectedVersion, cancellationToken).ConfigureAwait(false);
        var applied = await mirror.ApplyAsync(group, link, request.Mode, cancellationToken).ConfigureAwait(false);
        return await presenter.TransactionAsync(applied, cancellationToken).ConfigureAwait(false);
    }
}
