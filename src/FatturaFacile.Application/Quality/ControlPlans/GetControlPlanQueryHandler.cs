// <copyright file="GetControlPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Handles <see cref="GetControlPlanQuery"/>.</summary>
/// <param name="book">The plan book.</param>
public sealed class GetControlPlanQueryHandler(ControlPlanBook book) : IRequestHandler<GetControlPlanQuery, ControlPlanDto>
{
    /// <inheritdoc />
    public Task<ControlPlanDto> Handle(GetControlPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ControlPlanDto> HandleCoreAsync(GetControlPlanQuery request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return book.Describe(plan, await book.ParametersAsync(plan.Id, cancellationToken).ConfigureAwait(false));
    }
}
