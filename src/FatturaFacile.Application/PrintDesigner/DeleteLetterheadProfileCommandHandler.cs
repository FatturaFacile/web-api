// <copyright file="DeleteLetterheadProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="DeleteLetterheadProfileCommand"/>.</summary>
/// <param name="profiles">The letterhead profiles.</param>
/// <param name="templates">The templates.</param>
public sealed class DeleteLetterheadProfileCommandHandler(IRepository<TenantLetterheadProfile> profiles, IRepository<PrintDocumentTemplate> templates)
    : IRequestHandler<DeleteLetterheadProfileCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteLetterheadProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteLetterheadProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PrintDesignerErrors.LetterheadNotFound();
        var id = profile.Id;
        var users = await templates.ListAsync(t => t.LetterheadProfileId == id && t.TenantId != null, cancellationToken).ConfigureAwait(false);
        foreach (var template in users)
        {
            template.LetterheadProfileId = null;
            templates.Update(template);
        }

        profiles.Remove(profile);
        return Unit.Value;
    }
}
