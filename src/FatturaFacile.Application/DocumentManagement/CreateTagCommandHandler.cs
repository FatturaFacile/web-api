// <copyright file="CreateTagCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CreateTagCommand"/>.</summary>
/// <param name="tags">The tags.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateTagCommandHandler(IRepository<DmsTag> tags, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTagCommand, DmsTagItemDto>
{
    /// <inheritdoc/>
    public Task<DmsTagItemDto> Handle(CreateTagCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsTagItemDto> HandleCoreAsync(CreateTagCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name!.Trim();
        var existing = await tags.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (existing.Any(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw DmsTagErrors.NameTaken();
        }

        var tag = new DmsTag { Name = name, Color = string.IsNullOrWhiteSpace(request.Color) ? null : request.Color.Trim() };
        await tags.AddAsync(tag, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DmsTagItemDto>(tag);
    }
}
