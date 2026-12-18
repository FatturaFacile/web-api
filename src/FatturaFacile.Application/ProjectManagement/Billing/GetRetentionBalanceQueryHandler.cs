// <copyright file="GetRetentionBalanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Handles <see cref="GetRetentionBalanceQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="book">The billing contracts.</param>
public sealed class GetRetentionBalanceQueryHandler(ProjectBook projects, BillingBook book) : IRequestHandler<GetRetentionBalanceQuery, RetentionBalanceDto>
{
    /// <inheritdoc/>
    public Task<RetentionBalanceDto> Handle(GetRetentionBalanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetentionBalanceDto> HandleCoreAsync(GetRetentionBalanceQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        return await book.BalanceAsync(contract, cancellationToken).ConfigureAwait(false);
    }
}
