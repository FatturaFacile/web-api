// <copyright file="GetRetainerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>Handles <see cref="GetRetainerQuery"/>: the balance and the latest hundred movements.</summary>
/// <param name="projects">The projects.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="retainer">The retainer.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetRetainerQueryHandler(ProjectBook projects, BillingBook book, RetainerBook retainer, IMapper mapper) : IRequestHandler<GetRetainerQuery, RetainerDto>
{
    private const int LatestEntries = 100;

    /// <inheritdoc/>
    public Task<RetainerDto> Handle(GetRetainerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetainerDto> HandleCoreAsync(GetRetainerQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var latest = await retainer.LatestAsync(contract, LatestEntries, cancellationToken).ConfigureAwait(false);
        return new RetainerDto
        {
            Balance = await retainer.BalanceAsync(contract, cancellationToken).ConfigureAwait(false),
            Entries = mapper.Map<List<RetainerEntryDto>>(latest),
        };
    }
}
