// <copyright file="SaveIntercompanyPeriodRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="SaveIntercompanyPeriodRateCommand"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="rates">The period rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveIntercompanyPeriodRateCommandHandler(
    IntercompanyGroupScope scope,
    IRepository<IntercompanyPeriodRate> rates,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveIntercompanyPeriodRateCommand, IntercompanyPeriodRateDto>
{
    /// <inheritdoc />
    public Task<IntercompanyPeriodRateDto> Handle(SaveIntercompanyPeriodRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyPeriodRateDto> HandleCoreAsync(SaveIntercompanyPeriodRateCommand request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var currency = request.Currency!.ToUpperInvariant();
        var type = request.RateType!;
        var end = request.PeriodEnd!.Value;
        if (string.Equals(currency, group.GroupCurrency, StringComparison.OrdinalIgnoreCase))
        {
            throw IntercompanyErrors.RateGroupCurrency();
        }

        var value = Math.Round(request.Rate!.Value, 8, MidpointRounding.AwayFromZero);
        if (value <= 0m)
        {
            throw IntercompanyErrors.RateInvalid();
        }

        var existing = (await rates.ListAsync(
            r => r.GroupCurrency == group.GroupCurrency && r.Currency == currency && r.RateType == type && r.PeriodEnd == end,
            cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        IntercompanyPeriodRate rate;
        if (existing is null)
        {
            rate = new IntercompanyPeriodRate { Currency = currency, GroupCurrency = group.GroupCurrency, RateType = type, PeriodEnd = end };
            rate.AssignTenant(group.TenantId);
            await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rate = (await rates.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false))!;
        }

        rate.GroupId = group.Id;
        rate.Rate = value;
        rate.Note = request.Note;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IntercompanyPeriodRateDto>(rate);
    }
}
