// <copyright file="GetRmaPhotoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RmaEngine.Common;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Photos;

/// <summary>
/// Reads a stored photo; the path must belong to the folder of the active company.
/// </summary>
/// <param name="store">The photo store.</param>
/// <param name="tenants">The tenant of the request.</param>
public sealed class GetRmaPhotoQueryHandler(IRmaPhotoStore store, ITenantProvider tenants) : IRequestHandler<GetRmaPhotoQuery, RmaPhotoFile>
{
    /// <inheritdoc/>
    public Task<RmaPhotoFile> Handle(GetRmaPhotoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaPhotoFile> HandleCoreAsync(GetRmaPhotoQuery request, CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId ?? throw RmaEngineErrors.PhotoNotFound();
        var prefix = $"{StoreRmaPhotosCommandHandler.Folder}/{tenant:D}/";
        var path = request.Path;
        if (string.IsNullOrEmpty(path) || !path.StartsWith(prefix, StringComparison.Ordinal) || path.Contains("..", StringComparison.Ordinal))
        {
            throw RmaEngineErrors.PhotoNotFound();
        }

        var content = await store.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw RmaEngineErrors.PhotoNotFound();
        return new RmaPhotoFile(content, RmaPhotoUpload.ContentTypeOf(Path.GetExtension(path).TrimStart('.')));
    }
}
