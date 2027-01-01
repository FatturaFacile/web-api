// <copyright file="GetCrmLeadSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="GetCrmLeadSettingsQuery"/>.</summary>
/// <param name="settings">The settings.</param>
public sealed class GetCrmLeadSettingsQueryHandler(CrmLeadSettingsStore settings) : IRequestHandler<GetCrmLeadSettingsQuery, CrmLeadSettingDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadSettingDto> Handle(GetCrmLeadSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<CrmLeadSettingDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        CrmLeadSettingDto.From(await settings.GetAsync(cancellationToken).ConfigureAwait(false));
}
