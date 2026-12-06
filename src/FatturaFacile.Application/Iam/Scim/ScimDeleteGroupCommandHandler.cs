// <copyright file="ScimDeleteGroupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimDeleteGroupCommand"/>.
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="logger">The provisioning log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScimDeleteGroupCommandHandler(IRepository<ScimGroupMapping> mappings, ScimProvisioningLogger logger, IUnitOfWork unitOfWork)
    : IRequestHandler<ScimDeleteGroupCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ScimDeleteGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var mapping = await mappings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Group", id);
        mappings.Remove(mapping);
        await logger.RecordAsync(ScimLogStatuses.GroupResource, "delete", success: true, id.ToString(), mapping.GroupName, error: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
