// <copyright file="UpdateFolderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="UpdateFolderCommand"/>.</summary>
/// <param name="folders">The folders.</param>
/// <param name="access">Who may do what.</param>
/// <param name="rules">The folder rules.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateFolderCommandHandler(
    IRepository<DmsFolder> folders,
    DmsAccess access,
    DmsFolderRules rules,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateFolderCommand, DmsFolderDto>
{
    /// <inheritdoc/>
    public Task<DmsFolderDto> Handle(UpdateFolderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsFolderDto> HandleCoreAsync(UpdateFolderCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var folder = await folders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DmsFolderErrors.NotFound();
        var name = request.Name!.Trim();
        var parentId = request.ParentId.HasValue ? request.ParentId.Value : folder.ParentId;
        await rules.EnsureValidAsync(folder.Id, name, parentId, cancellationToken).ConfigureAwait(false);
        folder.Name = name;
        folder.ParentId = parentId;
        if (request.AccessRoles.HasValue)
        {
            folder.AccessRolesJson = DmsJson.WriteRoles((request.AccessRoles.Value ?? []).Select(r => r.Trim()));
        }

        folders.Update(folder);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DmsFolderDto>(folder);
    }
}
