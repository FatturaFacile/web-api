// <copyright file="GetAssociationSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Settings;

/// <summary>Reads the settings; a company that never saved them sees the defaults.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="jurisdiction">The settings of the module.</param>
public sealed class GetAssociationSettingsQueryHandler(AssociationCapabilityGate gate, AssociationJurisdiction jurisdiction)
    : IRequestHandler<GetAssociationSettingsQuery, AssociationSettingsDto>
{
    /// <inheritdoc/>
    public Task<AssociationSettingsDto> Handle(GetAssociationSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<AssociationSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        return AssociationSettingsMapping.ToDto(await jurisdiction.SettingsAsync(cancellationToken).ConfigureAwait(false));
    }
}
