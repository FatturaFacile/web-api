// <copyright file="UpdateRecurringContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Handles <see cref="UpdateRecurringContractCommand"/>.
/// </summary>
/// <param name="catalogue">The contracts.</param>
/// <param name="writer">The contract writer.</param>
/// <param name="presenter">The contract presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRecurringContractCommandHandler(
    RecurringContractCatalogue catalogue,
    RecurringContractWriter writer,
    RecurringContractPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateRecurringContractCommand, RecurringContractDto>
{
    /// <inheritdoc/>
    public Task<RecurringContractDto> Handle(UpdateRecurringContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecurringContractDto> HandleCoreAsync(UpdateRecurringContractCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await writer.ApplyAsync(contract, command, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, includeLogs: true, cancellationToken).ConfigureAwait(false);
    }
}
