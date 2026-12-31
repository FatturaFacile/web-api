// <copyright file="DeleteCustomPrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="DeleteCustomPrintTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="clock">The clock.</param>
/// <param name="user">The user.</param>
/// <param name="repository">The repository.</param>
public sealed class DeleteCustomPrintTemplateCommandHandler(
    CustomPrintTemplates templates,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    ICurrentUserService user,
    IRepository<CustomPrintTemplate> repository) : IRequestHandler<DeleteCustomPrintTemplateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteCustomPrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await templates.EnsureWritableAsync(template, cancellationToken).ConfigureAwait(false);
        template.MarkDeleted(clock.UtcNow, user.UserId);
        repository.Update(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
