// <copyright file="ListPrintLogosQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="ListPrintLogosQuery"/>.</summary>
/// <param name="assets">The file store of the pictures.</param>
/// <param name="profiles">The letterhead profiles.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class ListPrintLogosQueryHandler(IPrintAssetStore assets, IRepository<TenantLetterheadProfile> profiles, ITenantProvider tenantProvider)
    : IRequestHandler<ListPrintLogosQuery, IReadOnlyList<PrintLogoDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrintLogoDto>> Handle(ListPrintLogosQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PrintLogoDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        if (tenantProvider.TenantId is not { } tenantId)
        {
            return [];
        }

        var stored = await assets.ListAsync(tenantId, PrintLogoRules.Folder, cancellationToken).ConfigureAwait(false);
        var rows = await profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var used = rows.SelectMany(profile => new[] { profile.LogoAssetPath, profile.SecondaryLogoPath }).OfType<string>().ToHashSet(StringComparer.Ordinal);
        return
        [
            .. stored
                .Where(asset => PrintLogoRules.IsStoredName(Path.GetFileName(asset.Path)))
                .OrderByDescending(asset => asset.ModifiedAt)
                .ThenBy(asset => asset.Path, StringComparer.Ordinal)
                .Select(asset => new PrintLogoDto
                {
                    Name = Path.GetFileName(asset.Path),
                    Path = asset.Path,
                    ContentType = PrintLogoRules.ContentTypeOf(asset.Path),
                    SizeBytes = asset.Length,
                    UploadedAt = asset.ModifiedAt,
                    InUse = used.Contains(asset.Path),
                }),
        ];
    }
}
