// <copyright file="ArchiveCustomFieldDefinitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Handles <see cref="ArchiveCustomFieldDefinitionCommand"/>.</summary>
/// <param name="store">The definitions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="user">The caller.</param>
public sealed class ArchiveCustomFieldDefinitionCommandHandler(ICustomFieldDefinitionStore store, IUnitOfWork unitOfWork, IDateTimeProvider clock, ICurrentUserService user) : IRequestHandler<ArchiveCustomFieldDefinitionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ArchiveCustomFieldDefinitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(ArchiveCustomFieldDefinitionCommand request, CancellationToken cancellationToken)
    {
        var definition = await store.FindAsync(request.Id, withArchived: false, cancellationToken).ConfigureAwait(false)
            ?? throw CustomFieldErrors.DefinitionNotFound();
        definition.IsActive = false;
        definition.MarkDeleted(clock.UtcNow, user.UserId);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
