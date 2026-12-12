// <copyright file="GetF24DeadlinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Scadenzario;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="GetF24DeadlinesQuery"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="translator">The translator.</param>
/// <param name="time">The clock.</param>
public sealed class GetF24DeadlinesQueryHandler(IRepository<F24Delegation> delegations, ITranslator translator, TimeProvider time) : IRequestHandler<GetF24DeadlinesQuery, IReadOnlyList<F24DeadlineDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<F24DeadlineDto>> Handle(GetF24DeadlinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<F24DeadlineDto>> HandleCoreAsync(GetF24DeadlinesQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var year = F24QueryValues.TryInt(request.Year, 2000, 2100, out var parsed) ? parsed : today.Year;
        var from = new DateOnly(year, 1, 1);
        var to = new DateOnly(year, 12, 31);
        var paid = (await delegations.ListAsync(d => d.PaymentDate >= from && d.PaymentDate <= to, cancellationToken).ConfigureAwait(false))
            .ToLookup(d => d.PaymentDate);
        var result = new List<F24DeadlineDto>();
        foreach (var deadline in F24DeadlineCalendar.ForYear(year))
        {
            var matching = paid[deadline.DueDate].OrderBy(d => d.Id).ToList();
            var settled = matching.Count > 0 && matching.TrueForAll(d => string.Equals(d.Status, F24DelegationStatuses.Paid, StringComparison.Ordinal)
                || string.Equals(d.Status, F24DelegationStatuses.Settled, StringComparison.Ordinal));
            var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["period"] = deadline.Period };
            var label = await translator.TranslateAsync("treasury.f24_deadlines." + deadline.Kind, locale: null, parameters, cancellationToken).ConfigureAwait(false);
            var past = deadline.DueDate < today;
            var overdue = past && !settled;
            result.Add(new F24DeadlineDto(
                deadline.Kind + ":" + deadline.Period,
                deadline.Kind,
                deadline.Period,
                deadline.NominalDate,
                deadline.DueDate,
                deadline.TaxCodes,
                label ?? $"{deadline.Kind} {deadline.Period}",
                overdue,
                [.. matching.Select(d => new F24DeadlineDelegationDto(d.Id, d.Status, d.TotalPayable))]));
        }

        return result;
    }
}
