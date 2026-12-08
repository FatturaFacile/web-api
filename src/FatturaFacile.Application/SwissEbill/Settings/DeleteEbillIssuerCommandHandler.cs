// <copyright file="DeleteEbillIssuerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Handles <see cref="DeleteEbillIssuerCommand"/>.
/// </summary>
/// <param name="settings">The issuers.</param>
/// <param name="transmissions">The transmissions.</param>
public sealed class DeleteEbillIssuerCommandHandler(EbillSettingStore settings, IRepository<EbillTransmission> transmissions)
    : IRequestHandler<DeleteEbillIssuerCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeleteEbillIssuerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteEbillIssuerCommand request, CancellationToken cancellationToken)
    {
        var setting = await settings.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (setting.IsDefault)
        {
            throw new ConflictException(EbillErrors.IssuerIsDefault, "The default issuer cannot be deleted: make another issuer the default first.");
        }

        if (await transmissions.AnyAsync(t => t.IssuerSettingId == setting.Id, cancellationToken).ConfigureAwait(false))
        {
            throw new ConflictException(EbillErrors.IssuerInUse, "This issuer has transmissions and cannot be deleted: disable it instead.");
        }

        settings.Remove(setting);
        return Unit.Value;
    }
}
