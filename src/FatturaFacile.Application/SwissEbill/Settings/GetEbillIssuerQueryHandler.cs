// <copyright file="GetEbillIssuerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Handles <see cref="GetEbillIssuerQuery"/>.
/// </summary>
/// <param name="settings">The issuers.</param>
public sealed class GetEbillIssuerQueryHandler(EbillSettingStore settings) : IRequestHandler<GetEbillIssuerQuery, EbillSettingDto>
{
    /// <inheritdoc />
    public Task<EbillSettingDto> Handle(GetEbillIssuerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillSettingDto> HandleCoreAsync(GetEbillIssuerQuery request, CancellationToken cancellationToken) =>
        EbillSettingPresenter.Present(await settings.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
