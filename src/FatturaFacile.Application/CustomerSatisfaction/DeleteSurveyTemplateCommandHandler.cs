// <copyright file="DeleteSurveyTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Soft-deletes a rule.
/// </summary>
/// <param name="templates">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSurveyTemplateCommandHandler(IRepository<SurveyTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSurveyTemplateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteSurveyTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteSurveyTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.TemplateNotFound();
        template.IsActive = false;
        templates.Remove(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
