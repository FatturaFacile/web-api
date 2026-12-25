// <copyright file="WriteOffIntercompanyItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="WriteOffIntercompanyItemCommand"/>.
/// </summary>
/// <param name="access">The reconciliation access.</param>
/// <param name="resolver">The manual actions.</param>
/// <param name="presenter">The presenter.</param>
public sealed class WriteOffIntercompanyItemCommandHandler(
    IntercompanyReconciliationAccess access,
    IntercompanyReconciliationResolver resolver,
    IntercompanyReconciliationPresenter presenter)
    : IRequestHandler<WriteOffIntercompanyItemCommand, IntercompanyReconciliationItemDto>
{
    /// <inheritdoc />
    public Task<IntercompanyReconciliationItemDto> Handle(WriteOffIntercompanyItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyReconciliationItemDto> HandleCoreAsync(WriteOffIntercompanyItemCommand request, CancellationToken cancellationToken)
    {
        var (item, _) = await access.ItemAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await resolver.ResolveAsync(item, IntercompanyVocabulary.WrittenOff, request.Reason!.Trim(), adjustment: null, cancellationToken).ConfigureAwait(false);
        return await presenter.ItemAsync(item, cancellationToken).ConfigureAwait(false);
    }
}
