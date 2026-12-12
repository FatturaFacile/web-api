// <copyright file="UpdateF24DelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="UpdateF24DelegationCommand"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="lines">The lines.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateF24DelegationCommandHandler(IRepository<F24Delegation> delegations, IRepository<F24DelegationLine> lines, F24DelegationStore store, IUnitOfWork unitOfWork) : IRequestHandler<UpdateF24DelegationCommand, F24DelegationDto>
{
    /// <inheritdoc/>
    public Task<F24DelegationDto> Handle(UpdateF24DelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24DelegationDto> HandleCoreAsync(UpdateF24DelegationCommand request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        F24DelegationGuard.EnsureEditable(delegation);
        foreach (var old in await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(old);
        }

        var rows = F24DelegationWriter.Apply(delegation, request.Input);
        foreach (var line in rows)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        delegations.Update(delegation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, rows);
    }
}
