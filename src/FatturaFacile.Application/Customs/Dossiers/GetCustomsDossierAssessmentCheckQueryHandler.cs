// <copyright file="GetCustomsDossierAssessmentCheckQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="GetCustomsDossierAssessmentCheckQuery"/>.</summary>
/// <param name="store">The dossiers.</param>
public sealed class GetCustomsDossierAssessmentCheckQueryHandler(CustomsDossierStore store)
    : IRequestHandler<GetCustomsDossierAssessmentCheckQuery, CustomsBillingCheckDto>
{
    /// <inheritdoc/>
    public Task<CustomsBillingCheckDto> Handle(GetCustomsDossierAssessmentCheckQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsBillingCheckDto> HandleCoreAsync(GetCustomsDossierAssessmentCheckQuery request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var charges = await store.ChargesAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        var decisions = await store.AssessmentsAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        return CustomsDossierCalculator.BillingCheck(charges, CustomsDossierCalculator.Latest(decisions));
    }
}
