// <copyright file="ListExitInterviewsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="ListExitInterviewsQuery"/>.</summary>
/// <param name="interviews">The interviews.</param>
/// <param name="employees">The employees.</param>
/// <param name="protector">The protector the feedback was stored with.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListExitInterviewsQueryHandler(IRepository<ExitInterview> interviews, OffboardingEmployees employees, ISecretProtector protector, IGridQuery gridQuery)
    : IRequestHandler<ListExitInterviewsQuery, GridResult<ExitInterviewDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ExitInterviewDto>> Handle(ListExitInterviewsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ExitInterviewDto>> HandleCoreAsync(ListExitInterviewsQuery request, CancellationToken cancellationToken)
    {
        var query = interviews.Query();
        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(x => x.EmployeeId == employeeId);
        }

        if (request.ReasonCode is { Length: > 0 } reason)
        {
            query = query.Where(x => x.ReasonCode == reason);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.ConductedOn).ThenByDescending(x => x.Id), OffboardingListing.Interviews, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var people = await employees.ByIdAsync((result.Page?.Items ?? []).Select(x => x.EmployeeId), cancellationToken).ConfigureAwait(false);
        return result.Map(x => OffboardingViews.InterviewOf(x, people.GetValueOrDefault(x.EmployeeId), protector));
    }
}
