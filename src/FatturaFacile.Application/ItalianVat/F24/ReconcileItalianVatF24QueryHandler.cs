// <copyright file="ReconcileItalianVatF24QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Handles <see cref="ReconcileItalianVatF24Query"/>.
/// </summary>
/// <param name="certifications">The certifications.</param>
/// <param name="reader">The F24 reader.</param>
public sealed class ReconcileItalianVatF24QueryHandler(IRepository<ItalianVatCuCertification> certifications, ItalianVatF24Reader reader)
    : IRequestHandler<ReconcileItalianVatF24Query, ItalianVatF24ReconciliationDto>
{
    private const decimal Tolerance = 0.01m;

    /// <inheritdoc />
    public Task<ItalianVatF24ReconciliationDto> Handle(ReconcileItalianVatF24Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Year, cancellationToken);
    }

    private async Task<ItalianVatF24ReconciliationDto> HandleCoreAsync(int year, CancellationToken cancellationToken)
    {
        var certified = (await certifications.ListAsync(c => c.Year == year, cancellationToken).ConfigureAwait(false))
            .Sum(c => c.WithheldAmount + c.ContributionsAmount);
        var rows = await reader.ListAsync(year, cancellationToken).ConfigureAwait(false);
        var due = rows.Sum(p => p.AmountDue);
        var paid = rows.Sum(p => p.AmountPaid);
        var dueDifference = ItalianVatMoney.Round2(certified - due);
        var unpaid = ItalianVatMoney.Round2(due - paid);
        var balanced = Math.Abs(dueDifference) < Tolerance && Math.Abs(unpaid) < Tolerance;
        return new ItalianVatF24ReconciliationDto(
            year,
            ItalianVatMoney.Round2(certified),
            ItalianVatMoney.Round2(due),
            ItalianVatMoney.Round2(paid),
            dueDifference,
            unpaid,
            balanced ? "balanced" : "unbalanced",
            [
                .. rows.GroupBy(p => p.TaxCode, StringComparer.Ordinal).Select(g =>
                {
                    var codeDue = g.Sum(p => p.AmountDue);
                    var codePaid = g.Sum(p => p.AmountPaid);
                    return new ItalianVatF24TaxCodeDto(g.Key, ItalianVatMoney.Round2(codeDue), ItalianVatMoney.Round2(codePaid), ItalianVatMoney.Round2(codeDue - codePaid));
                }),
            ]);
    }
}
