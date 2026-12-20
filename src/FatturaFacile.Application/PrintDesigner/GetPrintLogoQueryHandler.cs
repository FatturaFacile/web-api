// <copyright file="GetPrintLogoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="GetPrintLogoQuery"/>; a name that this module did not generate is a logo that does not exist.</summary>
/// <param name="assets">The file store of the pictures.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class GetPrintLogoQueryHandler(IPrintAssetStore assets, ITenantProvider tenantProvider) : IRequestHandler<GetPrintLogoQuery, PrintLogoFile>
{
    /// <inheritdoc/>
    public Task<PrintLogoFile> Handle(GetPrintLogoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintLogoFile> HandleCoreAsync(GetPrintLogoQuery request, CancellationToken cancellationToken)
    {
        if (!PrintLogoRules.IsStoredName(request.Name) || tenantProvider.TenantId is not { } tenantId)
        {
            throw PrintDesignerErrors.LogoNotFound();
        }

        var bytes = await assets.ReadAsync(tenantId, PrintLogoRules.PathOf(request.Name), cancellationToken).ConfigureAwait(false) ?? throw PrintDesignerErrors.LogoNotFound();
        return new PrintLogoFile(request.Name, PrintLogoRules.ContentTypeOf(request.Name), bytes);
    }
}
