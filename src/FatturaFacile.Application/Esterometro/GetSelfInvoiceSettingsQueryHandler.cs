// <copyright file="GetSelfInvoiceSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Esterometro;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="GetSelfInvoiceSettingsQuery"/>: a company that never saved its settings gets the defaults, nothing is stored.</summary>
/// <param name="settingsReader">The settings.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetSelfInvoiceSettingsQueryHandler(SelfInvoiceSettingsReader settingsReader, IMapper mapper)
    : IRequestHandler<GetSelfInvoiceSettingsQuery, SelfInvoiceSettingDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceSettingDto> Handle(GetSelfInvoiceSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SelfInvoiceSettingDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var stored = await settingsReader.FindAsync(cancellationToken).ConfigureAwait(false);
        // The defaults are not a stored record: they have no identifier
        return stored is null
            ? mapper.Map<SelfInvoiceSettingDto>(new SelfInvoiceSetting()) with { Id = null }
            : mapper.Map<SelfInvoiceSettingDto>(stored);
    }
}
