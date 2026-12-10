// <copyright file="DeleteClmClauseTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Handles <see cref="DeleteClmClauseTemplateCommand"/>.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="templates">The clause templates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteClmClauseTemplateCommandHandler(ClmCatalogue catalogue, IRepository<ClmClauseTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteClmClauseTemplateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteClmClauseTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteClmClauseTemplateCommand command, CancellationToken cancellationToken)
    {
        var template = await catalogue.RequireTemplateAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (template.TenantId is null)
        {
            throw ClmErrors.GlobalTemplateReadonly();
        }

        templates.Remove(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
