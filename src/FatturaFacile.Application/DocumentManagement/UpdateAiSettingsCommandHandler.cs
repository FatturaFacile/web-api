// <copyright file="UpdateAiSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="UpdateAiSettingsCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="settings">The AI settings of the company.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateAiSettingsCommandHandler(
    DmsAccess access,
    IRepository<TenantAiSetting> settings,
    IAuditLedger ledger,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateAiSettingsCommand, DmsAiSettingsDto>
{
    /// <summary>The module code of the audit entries.</summary>
    public const string ModuleCode = "DOCUMENTS";

    /// <summary>The action of the audit entry.</summary>
    public const string Action = "TENANT_AI_EXTERNAL_PROVIDERS_CHANGED";

    /// <inheritdoc/>
    public Task<DmsAiSettingsDto> Handle(UpdateAiSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsAiSettingsDto> HandleCoreAsync(UpdateAiSettingsCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var enabled = request.ExternalProvidersEnabled == true;
        var setting = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var before = setting?.ExternalProvidersEnabled;
        if (setting is null)
        {
            setting = new TenantAiSetting();
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            settings.Update(setting);
        }

        setting.ExternalProvidersEnabled = enabled;
        setting.ChangedBy = viewer.UserId;
        setting.ChangedAt = clock.UtcNow;
        await ledger.AppendAsync(
            new AppendAuditEntry(
                ModuleCode,
                Action,
                "tenant_ai_settings",
                setting.Id.ToString("D"),
                Before: before is null ? null : new Dictionary<string, object?>(StringComparer.Ordinal) { ["enabled"] = before },
                After: new Dictionary<string, object?>(StringComparer.Ordinal) { ["enabled"] = enabled }),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new DmsAiSettingsDto(enabled);
    }
}
