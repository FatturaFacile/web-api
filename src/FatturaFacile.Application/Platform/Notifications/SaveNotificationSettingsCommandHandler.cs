// <copyright file="SaveNotificationSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="SaveNotificationSettingsCommand"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="store">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveNotificationSettingsCommandHandler(NotificationUser user, NotificationSettingStore store, IUnitOfWork unitOfWork) : IRequestHandler<SaveNotificationSettingsCommand, NotificationSettingsDto>
{
    /// <inheritdoc/>
    public Task<NotificationSettingsDto> Handle(SaveNotificationSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationSettingsDto> HandleCoreAsync(SaveNotificationSettingsCommand request, CancellationToken cancellationToken)
    {
        var setting = await store.GetAsync(user.RequireId(), create: true, cancellationToken).ConfigureAwait(false);
        setting.QuietHoursEnabled = request.QuietHoursEnabled ?? setting.QuietHoursEnabled;
        setting.QuietStart = request.QuietStart ?? setting.QuietStart;
        setting.QuietEnd = request.QuietEnd ?? setting.QuietEnd;
        setting.Timezone = request.Timezone ?? setting.Timezone;
        setting.MutedUntil = request.HasMutedUntil ? request.MutedUntil?.UtcDateTime : setting.MutedUntil;
        setting.WhatsappNumber = request.HasWhatsappNumber ? request.WhatsappNumber : setting.WhatsappNumber;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return NotificationSettingsDto.From(setting);
    }
}
