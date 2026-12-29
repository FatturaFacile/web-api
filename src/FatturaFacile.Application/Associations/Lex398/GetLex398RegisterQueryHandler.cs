// <copyright file="GetLex398RegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Handles <see cref="GetLex398RegisterQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="register">The register.</param>
public sealed class GetLex398RegisterQueryHandler(AssociationCapabilityGate gate, Lex398Register register)
    : IRequestHandler<GetLex398RegisterQuery, Lex398RegisterDto>
{
    /// <inheritdoc/>
    public Task<Lex398RegisterDto> Handle(GetLex398RegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Lex398RegisterDto> HandleCoreAsync(GetLex398RegisterQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var rows = await register.EntriesAsync(request.Year, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<Lex398RateDto> byRate =
        [
            .. rows.GroupBy(e => e.VatRate).Select(g => new Lex398RateDto(g.Key, g.Sum(e => e.TaxableAmount), g.Sum(e => e.VatAmount))),
        ];
        var vat = byRate.Sum(r => r.Vat);
        var (percent, _) = await register.ParameterAsync(Lex398Register.FlatDeductionPercent, request.Year, cancellationToken).ConfigureAwait(false);
        decimal? deduction = percent is null ? null : Math.Round(vat * percent.Value / 100m, 2, MidpointRounding.AwayFromZero);

        return new Lex398RegisterDto(
            request.Year,
            [.. rows.Select(Lex398Register.ToDto)],
            byRate,
            new Lex398TotalsDto(byRate.Sum(r => r.Taxable), vat, percent, deduction, vat - deduction));
    }
}
