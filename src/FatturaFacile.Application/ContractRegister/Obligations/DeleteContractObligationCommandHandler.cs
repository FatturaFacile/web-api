// <copyright file="DeleteContractObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Handles <see cref="DeleteContractObligationCommand"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteContractObligationCommandHandler(ContractRegisterBook book, IRepository<ContractObligation> obligations, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteContractObligationCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteContractObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteContractObligationCommand command, CancellationToken cancellationToken)
    {
        var obligation = await book.RequireObligationAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!obligation.IsOpen)
        {
            throw ContractRegisterErrors.ObligationClosed();
        }

        obligations.Remove(obligation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
