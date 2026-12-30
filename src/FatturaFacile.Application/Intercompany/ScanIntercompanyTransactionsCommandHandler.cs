// <copyright file="ScanIntercompanyTransactionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ScanIntercompanyTransactionsCommand"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="mirror">The mirroring.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ScanIntercompanyTransactionsCommandHandler(
    IntercompanyGroupScope scope,
    IntercompanyMirrorService mirror,
    IntercompanyPresenter presenter)
    : IRequestHandler<ScanIntercompanyTransactionsCommand, IntercompanyScanResultDto>
{
    /// <inheritdoc />
    public Task<IntercompanyScanResultDto> Handle(ScanIntercompanyTransactionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyScanResultDto> HandleCoreAsync(ScanIntercompanyTransactionsCommand request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var entities = await scope.EntityIdsAsync(group, cancellationToken).ConfigureAwait(false);
        var (links, skipped) = await mirror.ScanAsync(group, entities, request.From, request.To, cancellationToken).ConfigureAwait(false);
        var failed = links.Count(l => string.Equals(l.Status, IntercompanyVocabulary.Failed, StringComparison.Ordinal));
        return new IntercompanyScanResultDto
        {
            Created = links.Count - failed,
            Skipped = skipped,
            Failed = failed,
            Transactions = await presenter.TransactionsAsync(links, cancellationToken).ConfigureAwait(false),
        };
    }
}
