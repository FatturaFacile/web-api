// <copyright file="GenerateStatutoryStatementsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="GenerateStatutoryStatementsCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="processor">The computations.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateStatutoryStatementsCommandHandler(
    IRepository<StatutoryDossier> dossiers,
    DossierAccess access,
    DossierProcessor processor,
    DossierViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateStatutoryStatementsCommand, DossierDetailDto>
{
    /// <inheritdoc/>
    public Task<DossierDetailDto> Handle(GenerateStatutoryStatementsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDetailDto> HandleCoreAsync(GenerateStatutoryStatementsCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var statements = await access.RequestAsync(dossier, standard: null, cancellationToken).ConfigureAwait(false);
        await processor.GenerateAsync(dossier, statements, cancellationToken).ConfigureAwait(false);
        dossiers.Update(dossier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
