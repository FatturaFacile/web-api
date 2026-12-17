// <copyright file="CreateCmmsAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Handles <see cref="CreateCmmsAssetCommand"/>.</summary>
/// <param name="book">The asset book.</param>
/// <param name="writer">The asset writer.</param>
/// <param name="hierarchyRules">The hierarchy rules.</param>
/// <param name="categories">The asset categories.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCmmsAssetCommandHandler(CmmsAssetBook book, CmmsAssetWriter writer, CmmsHierarchyRules hierarchyRules, IRepository<AssetCategory> categories, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCmmsAssetCommand, CmmsAssetDto>
{
    /// <inheritdoc/>
    public Task<CmmsAssetDto> Handle(CreateCmmsAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsAssetDto> HandleCoreAsync(CreateCmmsAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = new ManagedAsset { IsDepreciable = false, ParentAssetId = request.ParentId };
        asset.EnsureIdentity();
        if (request.ParentId is { } parentId)
        {
            await hierarchyRules.EnsureBelowAsync(request.AssetLevel.Value!, parentId, cancellationToken).ConfigureAwait(false);
        }

        asset.CategoryId = await CategoryAsync(cancellationToken).ConfigureAwait(false);
        await writer.ApplyAsync(asset, isNew: true, request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(asset, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> CategoryAsync(CancellationToken cancellationToken)
    {
        const string Code = "CMMS";
        var existing = await categories.ListAsync(x => x.Code == Code, cancellationToken).ConfigureAwait(false);
        if (existing.Count > 0)
        {
            return existing[0].Id;
        }

        var category = new AssetCategory { Code = Code, Name = "CMMS equipment", IsDepreciable = false };
        category.EnsureIdentity();
        await categories.AddAsync(category, cancellationToken).ConfigureAwait(false);
        return category.Id;
    }
}
