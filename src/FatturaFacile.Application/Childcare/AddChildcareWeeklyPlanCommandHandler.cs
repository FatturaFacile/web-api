// <copyright file="AddChildcareWeeklyPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="AddChildcareWeeklyPlanCommand"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="children">The children.</param>
/// <param name="plans">The weekly plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AddChildcareWeeklyPlanCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareWeeklyPlan> plans,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<AddChildcareWeeklyPlanCommand, ChildcareWeeklyPlanDto>
{
    /// <inheritdoc/>
    public Task<ChildcareWeeklyPlanDto> Handle(AddChildcareWeeklyPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareWeeklyPlanDto> HandleCoreAsync(AddChildcareWeeklyPlanCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        if (!await children.AnyAsync(c => c.Id == request.ChildId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.NotFound();
        }

        var plan = new ChildcareWeeklyPlan
        {
            ChildId = request.ChildId,
            ValidFrom = request.ValidFrom!.Value,
            ValidTo = request.ValidTo,
            DaysJson = JsonSerializer.Serialize(request.Days, JsonSerializerOptions.Web),
        };
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareWeeklyPlanDto>(plan);
    }
}
