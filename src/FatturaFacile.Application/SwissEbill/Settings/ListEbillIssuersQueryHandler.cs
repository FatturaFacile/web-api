// <copyright file="ListEbillIssuersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Handles <see cref="ListEbillIssuersQuery"/>.
/// </summary>
/// <param name="settings">The issuers.</param>
public sealed class ListEbillIssuersQueryHandler(EbillSettingStore settings)
    : IRequestHandler<ListEbillIssuersQuery, IReadOnlyList<EbillSettingDto>>
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<EbillSettingDto>> Handle(ListEbillIssuersQuery request, CancellationToken cancellationToken)
    {
        var issuers = await settings.ListAsync(cancellationToken).ConfigureAwait(false);
        return [.. issuers.Select(EbillSettingPresenter.Present)];
    }
}
