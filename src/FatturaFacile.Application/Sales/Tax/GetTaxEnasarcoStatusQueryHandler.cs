// <copyright file="GetTaxEnasarcoStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Handles <see cref="GetTaxEnasarcoStatusQuery"/>.
/// </summary>
/// <param name="enasarco">The ENASARCO figures.</param>
public sealed class GetTaxEnasarcoStatusQueryHandler(EnasarcoYearService enasarco) : IRequestHandler<GetTaxEnasarcoStatusQuery, TaxEnasarcoStatusDto>
{
    /// <inheritdoc />
    public Task<TaxEnasarcoStatusDto> Handle(GetTaxEnasarcoStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.ContactId!.Value, request.Year!.Value, cancellationToken);
    }

    private async Task<TaxEnasarcoStatusDto> HandleCoreAsync(Guid contactId, int year, CancellationToken cancellationToken)
    {
        var limits = await enasarco.LimitsAsync(year, cancellationToken).ConfigureAwait(false);
        var (commissions, contributions) = await enasarco.YearToDateAsync(contactId, year, cancellationToken).ConfigureAwait(false);
        return new TaxEnasarcoStatusDto(
            contactId,
            year,
            limits.Rate,
            commissions,
            limits.AnnualMaximumCommission,
            Math.Max(0m, limits.AnnualMaximumCommission - commissions),
            limits.AnnualMinimum,
            contributions,
            Math.Max(0m, limits.AnnualMinimum - contributions));
    }
}
