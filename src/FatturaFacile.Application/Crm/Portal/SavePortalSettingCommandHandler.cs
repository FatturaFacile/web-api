// <copyright file="SavePortalSettingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Portal;

/// <summary>
/// Handles <see cref="SavePortalSettingCommand"/>: the single settings row of the tenant is created on first save.
/// </summary>
/// <param name="settings">The portal setting repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePortalSettingCommandHandler(
    IRepository<PortalSetting> settings,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SavePortalSettingCommand, PortalSettingDto>
{
    /// <inheritdoc/>
    public Task<PortalSettingDto> Handle(SavePortalSettingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Lower(string? value) => value?.ToLowerInvariant();

    private static bool Flag(Optional<bool?> value, bool current) => value.HasValue ? value.Value ?? false : current;

    private static void Apply(PortalSetting setting, SavePortalSettingCommand command)
    {
        if (command.PortalSlug.HasValue || command.CustomDomain.HasValue)
        {
            setting.SetAddress(
                Lower(command.PortalSlug.Or(setting.PortalSlug)),
                Lower(command.CustomDomain.Or(setting.CustomDomain)));
        }

        if (command.LogoUrl.HasValue || command.FaviconUrl.HasValue || command.PrimaryColor.HasValue || command.SecondaryColor.HasValue)
        {
            setting.SetBranding(
                command.LogoUrl.Or(setting.LogoUrl),
                command.FaviconUrl.Or(setting.FaviconUrl),
                command.PrimaryColor.Or(setting.PrimaryColor),
                command.SecondaryColor.Or(setting.SecondaryColor));
        }

        if (command.SupportEmail.HasValue || command.PrivacyPolicyUrl.HasValue)
        {
            setting.SetSupport(command.SupportEmail.Or(setting.SupportEmail), command.PrivacyPolicyUrl.Or(setting.PrivacyPolicyUrl));
        }

        if (command.RequireOtp.HasValue || command.AllowPartialPayments.HasValue)
        {
            setting.SetBehavior(Flag(command.RequireOtp, setting.RequireOtp), Flag(command.AllowPartialPayments, setting.AllowPartialPayments));
        }
    }

    private async Task<PortalSettingDto> HandleCoreAsync(SavePortalSettingCommand command, CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId ?? throw new ForbiddenAccessException("tenant_context_required", "A tenant is required to save the portal settings.");
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        PortalSetting setting;
        if (rows.Count > 0)
        {
            setting = await settings.GetByIdAsync(rows[0].Id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(PortalSetting), rows[0].Id);
            Apply(setting, command);
        }
        else
        {
            setting = new PortalSetting();
            setting.AssignTenant(tenantId);
            Apply(setting, command);
            await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PortalSettingDto>(setting);
    }
}
