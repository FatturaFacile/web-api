// <copyright file="GetSignatureLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="GetSignatureLookupsQuery"/>.</summary>
/// <param name="configs">The provider configurations.</param>
/// <param name="templates">The templates.</param>
/// <param name="presenter">The provider presenter.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetSignatureLookupsQueryHandler(IRepository<SignatureProviderConfig> configs, IRepository<SignatureTemplate> templates, SignatureProviderPresenter presenter, IMapper mapper)
    : IRequestHandler<GetSignatureLookupsQuery, SignatureLookupsDto>
{
    /// <inheritdoc/>
    public Task<SignatureLookupsDto> Handle(GetSignatureLookupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SignatureLookupsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var activeConfigs = await configs.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        var activeTemplates = await templates.ListAsync(t => t.IsActive, cancellationToken).ConfigureAwait(false);
        return new SignatureLookupsDto
        {
            Levels = SignatureLevels.All,
            Jurisdictions = SignatureJurisdictions.All,
            RoutingModes = SignatureRoutingModes.All,
            AuthMethods = SignatureAuthMethods.All,
            Roles = SignatureRecipientRoles.All,
            SignableTypes = SignableTypes.All,
            Capabilities = SignatureProviderCatalog.All,
            Providers = presenter.MapAll(activeConfigs),
            Templates = [.. activeTemplates.OrderBy(t => t.DocumentType, StringComparer.Ordinal).ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ThenBy(t => t.Id).Select(mapper.Map<SignatureTemplateDto>)],
        };
    }
}
