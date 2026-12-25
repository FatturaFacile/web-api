// <copyright file="UnmatchIntercompanyItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="UnmatchIntercompanyItemCommand"/>.
/// </summary>
/// <param name="access">The reconciliation access.</param>
/// <param name="resolver">The manual actions.</param>
/// <param name="presenter">The presenter.</param>
public sealed class UnmatchIntercompanyItemCommandHandler(
    IntercompanyReconciliationAccess access,
    IntercompanyReconciliationResolver resolver,
    IntercompanyReconciliationPresenter presenter)
    : IRequestHandler<UnmatchIntercompanyItemCommand, IntercompanyReconciliationItemDto>
{
    /// <inheritdoc />
    public Task<IntercompanyReconciliationItemDto> Handle(UnmatchIntercompanyItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyReconciliationItemDto> HandleCoreAsync(UnmatchIntercompanyItemCommand request, CancellationToken cancellationToken)
    {
        var (item, _) = await access.ItemAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await resolver.UnmatchAsync(item, cancellationToken).ConfigureAwait(false);
        return await presenter.ItemAsync(item, cancellationToken).ConfigureAwait(false);
    }
}
