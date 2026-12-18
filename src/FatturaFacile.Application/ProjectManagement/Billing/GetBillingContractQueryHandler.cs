// <copyright file="GetBillingContractQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Handles <see cref="GetBillingContractQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="book">The billing contracts.</param>
public sealed class GetBillingContractQueryHandler(ProjectBook projects, BillingBook book) : IRequestHandler<GetBillingContractQuery, BillingContractDto?>
{
    /// <inheritdoc/>
    public Task<BillingContractDto?> Handle(GetBillingContractQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BillingContractDto?> HandleCoreAsync(GetBillingContractQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var contract = await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        return contract is null ? null : BillingContractDto.From(contract);
    }
}
