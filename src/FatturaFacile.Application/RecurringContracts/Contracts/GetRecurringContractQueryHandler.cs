// <copyright file="GetRecurringContractQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Handles <see cref="GetRecurringContractQuery"/>.
/// </summary>
/// <param name="catalogue">The contracts.</param>
/// <param name="presenter">The contract presenter.</param>
public sealed class GetRecurringContractQueryHandler(RecurringContractCatalogue catalogue, RecurringContractPresenter presenter)
    : IRequestHandler<GetRecurringContractQuery, RecurringContractDto>
{
    /// <inheritdoc/>
    public Task<RecurringContractDto> Handle(GetRecurringContractQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<RecurringContractDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, includeLogs: true, cancellationToken).ConfigureAwait(false);
    }
}
