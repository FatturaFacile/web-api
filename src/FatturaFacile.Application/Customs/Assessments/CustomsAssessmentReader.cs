// <copyright file="CustomsAssessmentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.TradeCompliance;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Reads the archived decisions that belong to a declaration.</summary>
/// <param name="decisions">The decisions.</param>
public sealed class CustomsAssessmentReader(IRepository<CustomsAssessmentDecision> decisions) : ICustomsAssessmentReader
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<CustomsAssessmentSummaryDto>> ListAsync(CancellationToken cancellationToken)
    {
        var found = await decisions.ListAsync(d => d.DeclarationId != null, cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.Select(d => new CustomsAssessmentSummaryDto(d.Id, d.DeclarationId!.Value, d.DocumentType, d.Version)
            {
                Mrn = d.Mrn,
                DutyAmount = d.DutyAmount,
                VatAmount = d.VatAmount,
                AmountNotCharged = d.AmountNotCharged,
            }),
        ];
    }
}
