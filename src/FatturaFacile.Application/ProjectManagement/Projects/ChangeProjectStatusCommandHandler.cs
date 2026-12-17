// <copyright file="ChangeProjectStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Handles <see cref="ChangeProjectStatusCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="book">The book.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangeProjectStatusCommandHandler(PrjAccess access, ProjectBook book, ProjectLifecycle lifecycle, IUnitOfWork unitOfWork)
    : IRequestHandler<ChangeProjectStatusCommand, ProjectDto>
{
    /// <inheritdoc/>
    public Task<ProjectDto> Handle(ChangeProjectStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProjectDto> HandleCoreAsync(ChangeProjectStatusCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        await lifecycle.ChangeAsync(project, request.Status!, request.Reason, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(project, cancellationToken).ConfigureAwait(false);
    }
}
