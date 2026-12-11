// <copyright file="UpdateReturnsSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Handles <see cref="UpdateReturnsSettingsCommand"/> (Laravel "ReturnsSettingsService::updateWindow").
/// </summary>
/// <param name="provider">The settings provider.</param>
/// <param name="settings">The settings.</param>
/// <param name="reader">The settings reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateReturnsSettingsCommandHandler(
    ReturnsSettingsProvider provider,
    IRepository<ReturnsSetting> settings,
    ReturnsSettingsReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateReturnsSettingsCommand, ReturnsSettingsDto>
{
    /// <inheritdoc/>
    public Task<ReturnsSettingsDto> Handle(UpdateReturnsSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReturnsSettingsDto> HandleCoreAsync(UpdateReturnsSettingsCommand command, CancellationToken cancellationToken)
    {
        var setting = await provider.EnsureAsync(cancellationToken).ConfigureAwait(false);
        setting.SetWindow(command.ReturnWindowDays.Value!.Value);
        settings.Update(setting);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PayloadAsync(cancellationToken).ConfigureAwait(false);
    }
}
