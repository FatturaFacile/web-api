// <copyright file="GenerateStatutoryCashFlowCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="GenerateStatutoryCashFlowCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="processor">The computations.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateStatutoryCashFlowCommandHandler(
    IRepository<StatutoryDossier> dossiers,
    DossierAccess access,
    DossierProcessor processor,
    DossierViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateStatutoryCashFlowCommand, DossierDetailDto>
{
    /// <inheritdoc/>
    public Task<DossierDetailDto> Handle(GenerateStatutoryCashFlowCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDetailDto> HandleCoreAsync(GenerateStatutoryCashFlowCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var bundle = StatementStore.Read(dossier);
        var year = await access.YearAsync(dossier.FiscalYearId, cancellationToken).ConfigureAwait(false);
        dossier.CashFlowMethod = request.Method ?? dossier.CashFlowMethod;
        await processor.CashFlowAsync(dossier, bundle, year, cancellationToken).ConfigureAwait(false);
        dossier.ValidatedAt = null;
        if (string.Equals(dossier.Status, StatutoryVocabulary.Validated, StringComparison.Ordinal))
        {
            dossier.Status = StatutoryVocabulary.Reclassified;
        }

        dossiers.Update(dossier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
