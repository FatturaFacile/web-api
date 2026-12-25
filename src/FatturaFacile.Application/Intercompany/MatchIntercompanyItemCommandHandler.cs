// <copyright file="MatchIntercompanyItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="MatchIntercompanyItemCommand"/>.
/// </summary>
/// <param name="access">The reconciliation access.</param>
/// <param name="resolver">The manual actions.</param>
/// <param name="presenter">The presenter.</param>
public sealed class MatchIntercompanyItemCommandHandler(
    IntercompanyReconciliationAccess access,
    IntercompanyReconciliationResolver resolver,
    IntercompanyReconciliationPresenter presenter)
    : IRequestHandler<MatchIntercompanyItemCommand, IntercompanyReconciliationItemDto>
{
    /// <inheritdoc />
    public Task<IntercompanyReconciliationItemDto> Handle(MatchIntercompanyItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyReconciliationItemDto> HandleCoreAsync(MatchIntercompanyItemCommand request, CancellationToken cancellationToken)
    {
        var (item, group) = await access.ItemAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await resolver.MatchAsync(group, item, request.CounterpartDocumentId!.Value, cancellationToken).ConfigureAwait(false);
        return await presenter.ItemAsync(item, cancellationToken).ConfigureAwait(false);
    }
}
