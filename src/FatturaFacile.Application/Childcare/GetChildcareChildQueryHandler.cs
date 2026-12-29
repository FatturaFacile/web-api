// <copyright file="GetChildcareChildQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="GetChildcareChildQuery"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="children">The children.</param>
/// <param name="persons">The reference persons.</param>
/// <param name="plans">The weekly plans.</param>
/// <param name="presenter">The record presenter.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetChildcareChildQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareReferencePerson> persons,
    IRepository<ChildcareWeeklyPlan> plans,
    ChildcareChildPresenter presenter,
    IMapper mapper)
    : IRequestHandler<GetChildcareChildQuery, ChildcareChildDto>
{
    /// <inheritdoc/>
    public Task<ChildcareChildDto> Handle(GetChildcareChildQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareChildDto> HandleCoreAsync(GetChildcareChildQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        var child = await children.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        var record = await presenter.PresentAsync(child, cancellationToken).ConfigureAwait(false);
        var people = await persons.ListAsync(p => p.ChildId == child.Id, cancellationToken).ConfigureAwait(false);
        var weekly = await plans.ListAsync(p => p.ChildId == child.Id, cancellationToken).ConfigureAwait(false);
        return record with
        {
            ReferencePersons = [.. people.OrderBy(p => p.CreatedAt).Select(presenter.Present)],
            WeeklyPlans = [.. weekly.OrderByDescending(p => p.ValidFrom).Select(mapper.Map<ChildcareWeeklyPlanDto>)],
        };
    }
}
