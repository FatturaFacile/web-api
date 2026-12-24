// <copyright file="SaveTaxVatRateIntervalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>
/// Handles <see cref="SaveTaxVatRateIntervalCommand"/>. The intervals of a code never overlap. The shared reference rows are read-only: the first
/// change of a shared code copies the code and its intervals into the company, and the copy replaces the shared code for that company only.
/// </summary>
/// <param name="codes">The codes.</param>
/// <param name="intervals">The rate intervals.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveTaxVatRateIntervalCommandHandler(
    IRepository<TaxEngineVatCode> codes,
    IRepository<TaxEngineVatRateInterval> intervals,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveTaxVatRateIntervalCommand, TaxVatCodeIntervalsDto>
{
    /// <inheritdoc/>
    public Task<TaxVatCodeIntervalsDto> Handle(SaveTaxVatRateIntervalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static TaxEngineVatRateInterval Clone(Guid codeId, TaxEngineVatRateInterval source) => new()
    {
        VatCodeId = codeId,
        ValidFrom = source.ValidFrom,
        ValidTo = source.ValidTo,
        Rate = source.Rate,
        EstvFormCode = source.EstvFormCode,
        SdiNaturaCode = source.SdiNaturaCode,
    };

    private async Task<TaxVatCodeIntervalsDto> HandleCoreAsync(SaveTaxVatRateIntervalCommand request, CancellationToken cancellationToken)
    {
        var code = await codes.GetByIdAsync(request.VatCodeId, cancellationToken).ConfigureAwait(false) is { IsDeleted: false } found
            ? found
            : throw TaxEngineErrors.VatCodeNotFound();
        var intervalId = request.IntervalId;
        var added = new HashSet<TaxEngineVatRateInterval>();
        var shared = code.TenantId is null ? code : null;
        if (shared is not null)
        {
            var codeText = shared.Code;
            var copies = await codes.ListAsync(c => c.Code == codeText && c.TenantId != null, cancellationToken).ConfigureAwait(false);
            code = copies.Count > 0 ? copies[0] : await CopyCodeAsync(shared, cancellationToken).ConfigureAwait(false);
        }

        var codeId = code.Id;
        var rows = (await intervals.ListAsync(i => i.VatCodeId == codeId, cancellationToken).ConfigureAwait(false)).ToList();
        if (shared is not null)
        {
            var sharedId = shared.Id;
            var sharedRows = await intervals.ListAsync(i => i.VatCodeId == sharedId, cancellationToken).ConfigureAwait(false);
            if (rows.Count == 0)
            {
                foreach (var source in sharedRows)
                {
                    var clone = Clone(codeId, source);
                    await intervals.AddAsync(clone, cancellationToken).ConfigureAwait(false);
                    rows.Add(clone);
                    _ = added.Add(clone);
                }
            }

            // An interval of the shared code stands for the interval of the copy that starts on the same day.
            if (sharedRows.FirstOrDefault(i => i.Id == intervalId) is { } original)
            {
                intervalId = rows.Find(i => i.ValidFrom == original.ValidFrom)?.Id;
                if (intervalId is null)
                {
                    throw TaxEngineErrors.IntervalNotFound();
                }
            }
        }

        var target = intervalId is null ? null : rows.Find(i => i.Id == intervalId) ?? throw TaxEngineErrors.IntervalNotFound();
        MakeRoom(rows.Where(i => i != target), added, request);

        if (target is null)
        {
            target = new TaxEngineVatRateInterval { VatCodeId = codeId };
            await intervals.AddAsync(target, cancellationToken).ConfigureAwait(false);
            rows.Add(target);
            _ = added.Add(target);
        }

        target.ValidFrom = request.ValidFromDate!.Value;
        target.ValidTo = request.ValidToDate;
        target.Rate = Math.Round(request.PercentageRate!.Value, 3, MidpointRounding.AwayFromZero);
        target.EstvFormCode = string.IsNullOrEmpty(request.EstvFormCodeCh) ? null : request.EstvFormCodeCh;
        target.SdiNaturaCode = string.IsNullOrEmpty(request.SdiNaturaCodeIt) ? null : request.SdiNaturaCodeIt;
        if (!added.Contains(target))
        {
            intervals.Update(target);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new TaxVatCodeIntervalsDto(
            code.Id,
            code.Code,
            code.Country,
            code.Category,
            code.TenantId is null,
            [.. rows.OrderBy(i => i.ValidFrom).Select(mapper.Map<TaxVatRateIntervalRowDto>)]);
    }

    private void MakeRoom(IEnumerable<TaxEngineVatRateInterval> siblings, HashSet<TaxEngineVatRateInterval> added, SaveTaxVatRateIntervalCommand request)
    {
        var from = request.ValidFromDate!.Value;
        var to = request.ValidToDate;
        foreach (var sibling in siblings.ToList())
        {
            var overlaps = (to is null || sibling.ValidFrom <= to) && (sibling.ValidTo is null || from <= sibling.ValidTo);
            if (!overlaps)
            {
                continue;
            }

            if (request.ClosePrevious != true || sibling.ValidFrom >= from)
            {
                throw TaxEngineErrors.IntervalOverlap();
            }

            sibling.ValidTo = from.AddDays(-1);
            if (!added.Contains(sibling))
            {
                intervals.Update(sibling);
            }
        }
    }

    private async Task<TaxEngineVatCode> CopyCodeAsync(TaxEngineVatCode shared, CancellationToken cancellationToken)
    {
        var copy = new TaxEngineVatCode
        {
            Code = shared.Code,
            Country = shared.Country,
            Category = shared.Category,
            SortOrder = shared.SortOrder,
            IsActive = shared.IsActive,
            Names = shared.Names,
            Wordings = shared.Wordings,
        };
        await codes.AddAsync(copy, cancellationToken).ConfigureAwait(false);
        return copy;
    }
}
