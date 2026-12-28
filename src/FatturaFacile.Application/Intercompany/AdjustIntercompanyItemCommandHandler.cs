// <copyright file="AdjustIntercompanyItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="AdjustIntercompanyItemCommand"/>.
/// </summary>
/// <param name="access">The reconciliation access.</param>
/// <param name="resolver">The manual actions.</param>
/// <param name="presenter">The presenter.</param>
public sealed class AdjustIntercompanyItemCommandHandler(
    IntercompanyReconciliationAccess access,
    IntercompanyReconciliationResolver resolver,
    IntercompanyReconciliationPresenter presenter)
    : IRequestHandler<AdjustIntercompanyItemCommand, IntercompanyReconciliationItemDto>
{
    /// <inheritdoc />
    public Task<IntercompanyReconciliationItemDto> Handle(AdjustIntercompanyItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyReconciliationItemDto> HandleCoreAsync(AdjustIntercompanyItemCommand request, CancellationToken cancellationToken)
    {
        var (item, _) = await access.ItemAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await resolver.ResolveAsync(item, IntercompanyVocabulary.Adjusted, request.Reason!.Trim(), Math.Round(request.AdjustmentAmount!.Value, 4, MidpointRounding.AwayFromZero), cancellationToken).ConfigureAwait(false);
        return await presenter.ItemAsync(item, cancellationToken).ConfigureAwait(false);
    }
}
