// <copyright file="AnchorPreservationChainCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="AnchorPreservationChainCommand"/>.</summary>
/// <param name="chain">The chain.</param>
/// <param name="access">Who may do what.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AnchorPreservationChainCommandHandler(DmsPreservationChain chain, DmsAccess access, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<AnchorPreservationChainCommand, IReadOnlyList<DmsPreservationLinkDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsPreservationLinkDto>> Handle(AnchorPreservationChainCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DmsPreservationLinkDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var viewer = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var added = await chain.AnchorAsync(viewer.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. added.Select(mapper.Map<DmsPreservationLinkDto>)];
    }
}
