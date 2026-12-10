// <copyright file="GetTenantReportSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Common;
using MediatR;

namespace FatturaFacile.Application.Reports.TenantSettings;

/// <summary>
/// Handles <see cref="GetTenantReportSettingsQuery"/>.
/// </summary>
/// <param name="access">The report access.</param>
/// <param name="reader">The settings reader.</param>
public sealed class GetTenantReportSettingsQueryHandler(ReportAccess access, ReportSettingsReader reader)
    : IRequestHandler<GetTenantReportSettingsQuery, TenantReportSettingDto>
{
    /// <inheritdoc/>
    public Task<TenantReportSettingDto> Handle(GetTenantReportSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<TenantReportSettingDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var tenant = await reader.FindTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var settings = await reader.SettingsAsync(tenantId, tenant, cancellationToken).ConfigureAwait(false);
        return ReportPresenter.Present(settings.Value, settings.Saved);
    }
}
