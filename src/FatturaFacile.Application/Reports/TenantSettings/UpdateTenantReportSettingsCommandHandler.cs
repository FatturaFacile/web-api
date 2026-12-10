// <copyright file="UpdateTenantReportSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.TenantSettings;

/// <summary>
/// Handles <see cref="UpdateTenantReportSettingsCommand"/>: the settings of the company are replaced, or created on the first
/// save (Laravel "updateOrCreate"), and the change is added to the audit trail.
/// </summary>
/// <param name="settings">The company settings.</param>
/// <param name="access">The report access.</param>
/// <param name="audit">The audit trail writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateTenantReportSettingsCommandHandler(
    IRepository<TenantReportSetting> settings,
    ReportAccess access,
    ReportAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateTenantReportSettingsCommand, TenantReportSettingDto>
{
    /// <inheritdoc/>
    public Task<TenantReportSettingDto> Handle(UpdateTenantReportSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static TenantReportSettingValues ToValues(UpdateTenantReportSettingsCommand c) => new()
    {
        Timezone = c.Timezone!,
        DefaultFrequency = c.DefaultFrequency!,
        DefaultSendTime = c.DefaultSendTime!,
        SenderName = c.SenderName,
        SenderEmail = c.SenderEmail,
        LogoUrl = c.LogoUrl,
        PrimaryColor = c.PrimaryColor!,
        SecondaryColor = c.SecondaryColor!,
        CustomHeaderHtml = c.CustomHeaderHtml,
        CustomFooterHtml = c.CustomFooterHtml,
        EnabledModules = c.EnabledModules!,
        RateLimitPerHour = c.RateLimitPerHour!.Value,
    };

    private async Task<TenantReportSettingDto> HandleCoreAsync(UpdateTenantReportSettingsCommand command, CancellationToken cancellationToken)
    {
        var tenantId = access.RequireTenant();
        var userId = access.RequireUser();
        var existing = (await settings.ListAsync(s => s.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var current = existing is null ? null : await settings.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        if (current is null)
        {
            current = new TenantReportSetting();
            current.AssignTenant(tenantId);
            await settings.AddAsync(current, cancellationToken).ConfigureAwait(false);
        }

        current.Apply(ToValues(command));
        await audit.RecordAsync(
            new ReportAuditEntry(ReportAuditEvents.TenantSettingsUpdated)
            {
                UserId = userId,
                Metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["timezone"] = current.Timezone,
                    ["default_frequency"] = current.DefaultFrequency,
                    ["enabled_modules"] = current.EffectiveEnabledModules(),
                },
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ReportPresenter.Present(current, saved: true);
    }
}
