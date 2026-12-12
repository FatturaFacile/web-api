// <copyright file="CreateF24DelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="CreateF24DelegationCommand"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="lines">The lines.</param>
/// <param name="store">The delegation reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateF24DelegationCommandHandler(IRepository<F24Delegation> delegations, IRepository<F24DelegationLine> lines, F24DelegationStore store, IUnitOfWork unitOfWork) : IRequestHandler<CreateF24DelegationCommand, F24DelegationDto>
{
    /// <inheritdoc/>
    public Task<F24DelegationDto> Handle(CreateF24DelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24DelegationDto> HandleCoreAsync(CreateF24DelegationCommand request, CancellationToken cancellationToken)
    {
        var delegation = new F24Delegation();
        var rows = F24DelegationWriter.Apply(delegation, request.Input);
        await delegations.AddAsync(delegation, cancellationToken).ConfigureAwait(false);
        foreach (var line in rows)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, rows);
    }
}
