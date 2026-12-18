// <copyright file="CreateScheduleGroupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="CreateScheduleGroupCommand"/>.</summary>
/// <param name="groups">The groups.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateScheduleGroupCommandHandler(IRepository<ScheduleGroup> groups, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateScheduleGroupCommand, ScheduleGroupDto>
{
    /// <inheritdoc/>
    public Task<ScheduleGroupDto> Handle(CreateScheduleGroupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScheduleGroupDto> HandleCoreAsync(CreateScheduleGroupCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Value!.Trim();
        if (await groups.AnyAsync(x => x.Name == name, cancellationToken).ConfigureAwait(false))
        {
            throw TimeRulesErrors.ScheduleGroupNameExists();
        }

        var group = new ScheduleGroup { Name = name, IsActive = request.IsActive.Or(fallback: null) ?? true };
        await groups.AddAsync(group, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ScheduleGroupDto>(group);
    }
}
