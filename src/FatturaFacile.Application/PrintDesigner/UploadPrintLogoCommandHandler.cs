// <copyright file="UploadPrintLogoCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="UploadPrintLogoCommand"/>: the logo is stored under a generated name, so that a name never carries a path.</summary>
/// <param name="assets">The file store of the pictures.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="clock">The clock.</param>
public sealed class UploadPrintLogoCommandHandler(IPrintAssetStore assets, ITenantProvider tenantProvider, TimeProvider clock)
    : IRequestHandler<UploadPrintLogoCommand, PrintLogoDto>
{
    /// <inheritdoc/>
    public Task<PrintLogoDto> Handle(UploadPrintLogoCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintLogoDto> HandleCoreAsync(UploadPrintLogoCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw PrintDesignerErrors.LogoNotFound();
        var stored = await assets.ListAsync(tenantId, PrintLogoRules.Folder, cancellationToken).ConfigureAwait(false);
        if (stored.Count >= PrintLogoRules.MaxLogos)
        {
            throw PrintDesignerErrors.LogoLimitReached();
        }

        var extension = PrintLogoRules.Detect(request.Content.Span) ?? throw new BusinessRuleViolationException("logo_type_unsupported", "The file is not a supported picture.");
        var name = Guid.NewGuid().ToString("N") + "." + extension;
        var path = PrintLogoRules.PathOf(name);
        await assets.WriteAsync(tenantId, path, request.Content.ToArray(), cancellationToken).ConfigureAwait(false);
        return new PrintLogoDto
        {
            Name = name,
            Path = path,
            ContentType = PrintLogoRules.ContentTypeOf(name),
            SizeBytes = request.Content.Length,
            UploadedAt = clock.GetUtcNow(),
            InUse = false,
        };
    }
}
