// <copyright file="GetRegisterContractQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Handles <see cref="GetRegisterContractQuery"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class GetRegisterContractQueryHandler(ContractRegisterBook book, ITenantCalendar calendar)
    : IRequestHandler<GetRegisterContractQuery, RegisterContractDto>
{
    /// <inheritdoc/>
    public Task<RegisterContractDto> Handle(GetRegisterContractQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RegisterContractDto> HandleCoreAsync(GetRegisterContractQuery query, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(query.Kind, query.ContractId, cancellationToken).ConfigureAwait(false);
        return ContractRegisterPresenter.PresentContract(contract, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
