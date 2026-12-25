// <copyright file="UpdateIntercompanySettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="UpdateIntercompanySettingsCommand"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="settings">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateIntercompanySettingsCommandHandler(
    IntercompanyGroupScope scope,
    IntercompanySettingsStore settings,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<UpdateIntercompanySettingsCommand, IntercompanySettingsDto>
{
    /// <inheritdoc />
    public Task<IntercompanySettingsDto> Handle(UpdateIntercompanySettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanySettingsDto> HandleCoreAsync(UpdateIntercompanySettingsCommand request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var stored = await settings.ForGroupAsync(group, cancellationToken).ConfigureAwait(false);
        stored.MirrorMode = request.MirrorMode!;
        stored.AutoMirror = request.AutoMirror!.Value;
        stored.SyncPayments = request.SyncPayments!.Value;
        stored.NettingEnabled = request.NettingEnabled!.Value;
        stored.AmountTolerance = Math.Round(request.AmountTolerance!.Value, 4, MidpointRounding.AwayFromZero);
        stored.DateToleranceDays = request.DateToleranceDays!.Value;
        stored.DefaultStandard = request.DefaultStandard!;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IntercompanySettingsDto>(stored);
    }
}
