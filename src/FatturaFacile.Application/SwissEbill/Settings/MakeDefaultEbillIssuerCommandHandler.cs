// <copyright file="MakeDefaultEbillIssuerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Handles <see cref="MakeDefaultEbillIssuerCommand"/>.
/// </summary>
/// <param name="settings">The issuers.</param>
public sealed class MakeDefaultEbillIssuerCommandHandler(EbillSettingStore settings)
    : IRequestHandler<MakeDefaultEbillIssuerCommand, EbillSettingDto>
{
    /// <inheritdoc />
    public Task<EbillSettingDto> Handle(MakeDefaultEbillIssuerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EbillSettingDto> HandleCoreAsync(MakeDefaultEbillIssuerCommand request, CancellationToken cancellationToken)
    {
        var setting = await settings.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await settings.MakeDefaultAsync(setting, cancellationToken).ConfigureAwait(false);
        return EbillSettingPresenter.Present(setting);
    }
}
