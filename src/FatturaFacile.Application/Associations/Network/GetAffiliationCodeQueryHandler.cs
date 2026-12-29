// <copyright file="GetAffiliationCodeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>Handles <see cref="GetAffiliationCodeQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="settings">The settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetAffiliationCodeQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationSetting> settings,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetAffiliationCodeQuery, AffiliationCodeDto>
{
    private const string CodeAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    private const int CodeLength = 32;

    /// <inheritdoc/>
    public Task<AffiliationCodeDto> Handle(GetAffiliationCodeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<AffiliationCodeDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireNetworkAsync(cancellationToken).ConfigureAwait(false);
        var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var setting = rows.Count > 0 ? await settings.GetByIdAsync(rows[0].Id, cancellationToken).ConfigureAwait(false) : null;
        if (setting?.NetworkCode is { } code)
        {
            return new AffiliationCodeDto(code);
        }

        var created = RandomNumberGenerator.GetString(CodeAlphabet, CodeLength);
        if (setting is null)
        {
            await settings.AddAsync(new AssociationSetting { NetworkCode = created }, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            setting.NetworkCode = created;
            settings.Update(setting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new AffiliationCodeDto(created);
    }
}
