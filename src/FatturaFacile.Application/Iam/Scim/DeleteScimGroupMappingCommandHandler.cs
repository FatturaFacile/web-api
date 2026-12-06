// <copyright file="DeleteScimGroupMappingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="DeleteScimGroupMappingCommand"/> (404 for an unknown mapping or one of another tenant).
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteScimGroupMappingCommandHandler(IRepository<ScimGroupMapping> mappings, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteScimGroupMappingCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteScimGroupMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var mapping = await mappings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ScimGroupMapping), id);
        mappings.Remove(mapping);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
