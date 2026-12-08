// <copyright file="GetEbillSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Handles <see cref="GetEbillSettingsQuery"/>.
/// </summary>
/// <param name="settings">The issuers.</param>
public sealed class GetEbillSettingsQueryHandler(EbillSettingStore settings) : IRequestHandler<GetEbillSettingsQuery, EbillSettingDto>
{
    /// <inheritdoc />
    public async Task<EbillSettingDto> Handle(GetEbillSettingsQuery request, CancellationToken cancellationToken) =>
        EbillSettingPresenter.Present(await settings.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false));
}
