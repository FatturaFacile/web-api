// <copyright file="ResolvePromiseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>Handles <see cref="ResolvePromiseCommand"/>.</summary>
/// <param name="promises">The promises to pay.</param>
/// <param name="resolver">Closes the promise.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ResolvePromiseCommandHandler(IRepository<CreditPromiseToPay> promises, PromiseResolver resolver, ITenantCalendar calendar, IMapper mapper)
    : IRequestHandler<ResolvePromiseCommand, PromiseToPayDto>
{
    /// <inheritdoc/>
    public Task<PromiseToPayDto> Handle(ResolvePromiseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PromiseToPayDto> HandleCoreAsync(ResolvePromiseCommand command, CancellationToken cancellationToken)
    {
        var promise = await promises.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.PromiseNotFound();
        var resolvedOn = command.ResolvedOn.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var closed = await resolver.ResolveAsync(promise, command.Outcome.Value!, command.PaidAmount.Value, resolvedOn, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PromiseToPayDto>(closed);
    }
}
