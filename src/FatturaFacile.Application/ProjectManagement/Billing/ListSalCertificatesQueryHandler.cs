// <copyright file="ListSalCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Handles <see cref="ListSalCertificatesQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="certificates">The SAL certificates.</param>
public sealed class ListSalCertificatesQueryHandler(ProjectBook projects, IRepository<PrjSalCertificate> certificates)
    : IRequestHandler<ListSalCertificatesQuery, IReadOnlyList<SalCertificateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SalCertificateDto>> Handle(ListSalCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SalCertificateDto>> HandleCoreAsync(ListSalCertificatesQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var found = await certificates.ListAsync(s => s.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(s => s.SalNumber).ThenBy(s => s.CreatedAt).Select(SalCertificateDto.From)];
    }
}
