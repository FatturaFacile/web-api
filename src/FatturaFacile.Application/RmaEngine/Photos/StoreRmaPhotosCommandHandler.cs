// <copyright file="StoreRmaPhotosCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RmaEngine.Common;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Photos;

/// <summary>
/// Stores evidence photos under the folder of the company ("rma/{tenant}/{id}.{ext}").
/// </summary>
/// <param name="store">The photo store.</param>
/// <param name="tenants">The tenant of the request.</param>
/// <param name="clock">The clock.</param>
public sealed class StoreRmaPhotosCommandHandler(IRmaPhotoStore store, ITenantProvider tenants, IDateTimeProvider clock) : IRequestHandler<StoreRmaPhotosCommand, IReadOnlyList<RmaStoredPhotoDto>>
{
    /// <summary>The folder of the photos in the store.</summary>
    public const string Folder = "rma";

    /// <summary>The kind of the photo of a customer.</summary>
    public const string CustomerKind = "customer";

    /// <inheritdoc/>
    public Task<IReadOnlyList<RmaStoredPhotoDto>> Handle(StoreRmaPhotosCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RmaStoredPhotoDto>> HandleCoreAsync(StoreRmaPhotosCommand request, CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId ?? throw RmaEngineErrors.PhotoNotFound();
        var kind = request.Kind.Value ?? CustomerKind;
        var stored = new List<RmaStoredPhotoDto>(request.Photos.Count);
        for (var index = 0; index < request.Photos.Count; index++)
        {
            var photo = request.Photos[index];
            var extension = RmaPhotoUpload.ExtensionOf(photo.ContentType) ?? throw RmaEngineErrors.NotAnImage(index);
            var path = $"{Folder}/{tenant:D}/{Guid.CreateVersion7():D}.{extension}";
            await store.SaveAsync(path, photo.Content, cancellationToken).ConfigureAwait(false);
            stored.Add(new RmaStoredPhotoDto(path, photo.Name, photo.ContentType, photo.Content.Length, kind, clock.UtcNow));
        }

        return stored;
    }
}
