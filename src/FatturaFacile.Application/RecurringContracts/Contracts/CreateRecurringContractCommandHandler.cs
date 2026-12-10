// <copyright file="CreateRecurringContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Handles <see cref="CreateRecurringContractCommand"/>.
/// </summary>
/// <param name="writer">The contract writer.</param>
/// <param name="presenter">The contract presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRecurringContractCommandHandler(
    RecurringContractWriter writer,
    RecurringContractPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateRecurringContractCommand, RecurringContractDto>
{
    /// <inheritdoc/>
    public Task<RecurringContractDto> Handle(CreateRecurringContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecurringContractDto> HandleCoreAsync(CreateRecurringContractCommand command, CancellationToken cancellationToken)
    {
        var contract = await writer.CreateAsync(command, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, includeLogs: false, cancellationToken).ConfigureAwait(false);
    }
}
