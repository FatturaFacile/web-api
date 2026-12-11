// <copyright file="ListContractObligationsOfContractQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Handles <see cref="ListContractObligationsOfContractQuery"/>.
/// </summary>
/// <param name="catalogue">The contract authoring catalogue, which knows both kinds of contract.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class ListContractObligationsOfContractQueryHandler(
    ContractAuthoringCatalogue catalogue,
    IRepository<ContractObligation> obligations,
    ITenantCalendar calendar) : IRequestHandler<ListContractObligationsOfContractQuery, IReadOnlyList<ContractObligationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContractObligationDto>> Handle(ListContractObligationsOfContractQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ContractObligationDto>> HandleCoreAsync(ListContractObligationsOfContractQuery query, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(query.Kind, query.ContractId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var items = await obligations.ListAsync(o => o.ContractKind == query.Kind && o.ContractId == query.ContractId, cancellationToken).ConfigureAwait(false);
        return [.. items.OrderBy(o => o.DueDate).ThenBy(o => o.CreatedAt).Select(o => ContractRegisterPresenter.PresentObligation(o, today))];
    }
}
