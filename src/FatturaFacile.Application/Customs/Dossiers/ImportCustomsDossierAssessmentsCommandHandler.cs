// <copyright file="ImportCustomsDossierAssessmentsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="ImportCustomsDossierAssessmentsCommand"/>.</summary>
/// <param name="store">The dossiers.</param>
/// <param name="charges">The charges.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportCustomsDossierAssessmentsCommandHandler(CustomsDossierStore store, IRepository<CustomsDossierCharge> charges, IUnitOfWork unitOfWork)
    : IRequestHandler<ImportCustomsDossierAssessmentsCommand, IReadOnlyList<CustomsDossierChargeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CustomsDossierChargeDto>> Handle(ImportCustomsDossierAssessmentsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CustomsDossierChargeDto>> HandleCoreAsync(ImportCustomsDossierAssessmentsCommand request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(dossier.Currency, "CHF", StringComparison.OrdinalIgnoreCase))
        {
            throw CustomsErrors.DossierNotInFrancs();
        }

        var all = await store.AssessmentsAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        var result = (await store.ChargesAsync(dossier.Id, cancellationToken).ConfigureAwait(false))
            .Where(c => c.AssessmentDecisionId is not null)
            .ToList();
        foreach (var decision in CustomsDossierCalculator.Latest(all))
        {
            if (decision.AmountNotCharged)
            {
                continue;
            }

            // A corrected decision updates the charge of its earlier version instead of adding to it.
            var versions = all.Where(a => string.Equals(a.Mrn, decision.Mrn, StringComparison.Ordinal) && string.Equals(a.DocumentType, decision.DocumentType, StringComparison.Ordinal)).Select(a => a.Id).ToHashSet();
            var charge = result.Find(c => CustomsDossierCalculator.IsCost(c) && versions.Contains(c.AssessmentDecisionId!.Value));
            if (charge is null)
            {
                charge = new CustomsDossierCharge { DossierId = dossier.Id };
                await charges.AddAsync(charge, cancellationToken).ConfigureAwait(false);
                result.Add(charge);
            }
            else
            {
                charge = await charges.GetByIdAsync(charge.Id, cancellationToken).ConfigureAwait(false) ?? charge;
                _ = result.RemoveAll(c => c.Id == charge.Id);
                result.Add(charge);
            }

            charge.Kind = CustomsChargeKinds.Cost;
            charge.Category = CustomsDossierCalculator.CategoryOf(decision.DocumentType);
            charge.IsDirect = true;
            charge.Description = string.Create(CultureInfo.InvariantCulture, $"{decision.DocumentType} {decision.Mrn} v{decision.Version}");
            charge.Amount = CustomsDossierCalculator.SignedAmount(decision);
            charge.Currency = dossier.Currency;
            charge.AssessmentDecisionId = decision.Id;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. result.Select(store.Present)];
    }
}
