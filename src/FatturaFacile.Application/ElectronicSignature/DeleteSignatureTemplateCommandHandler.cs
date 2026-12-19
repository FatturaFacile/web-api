// <copyright file="DeleteSignatureTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="DeleteSignatureTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
public sealed class DeleteSignatureTemplateCommandHandler(IRepository<SignatureTemplate> templates)
    : IRequestHandler<DeleteSignatureTemplateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSignatureTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSignatureTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.TemplateRecordNotFound();
        templates.Remove(template);
        return Unit.Value;
    }
}
