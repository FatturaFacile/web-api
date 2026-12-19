// <copyright file="CreateFolderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CreateFolderCommand"/>.</summary>
/// <param name="folders">The folders.</param>
/// <param name="access">Who may do what.</param>
/// <param name="rules">The folder rules.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateFolderCommandHandler(
    IRepository<DmsFolder> folders,
    DmsAccess access,
    DmsFolderRules rules,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFolderCommand, DmsFolderDto>
{
    /// <inheritdoc/>
    public Task<DmsFolderDto> Handle(CreateFolderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsFolderDto> HandleCoreAsync(CreateFolderCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var name = request.Name!.Trim();
        await rules.EnsureValidAsync(id: null, name, request.ParentId, cancellationToken).ConfigureAwait(false);
        var roles = (request.AccessRoles ?? []).Select(r => r.Trim());
        var folder = new DmsFolder { Name = name, ParentId = request.ParentId, AccessRolesJson = DmsJson.WriteRoles(roles) };
        await folders.AddAsync(folder, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DmsFolderDto>(folder);
    }
}
