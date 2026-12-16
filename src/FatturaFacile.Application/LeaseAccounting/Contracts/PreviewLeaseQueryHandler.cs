// <copyright file="PreviewLeaseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="PreviewLeaseQuery"/>.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PreviewLeaseQueryHandler(IRepository<LeaseContract> contracts, IMapper mapper) : IRequestHandler<PreviewLeaseQuery, LeasePreviewDto>
{
    /// <inheritdoc/>
    public Task<LeasePreviewDto> Handle(PreviewLeaseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeasePreviewDto> HandleCoreAsync(PreviewLeaseQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw LeaseErrors.ContractNotFound();
        var measured = LeaseMeasurer.Initial(contract);
        return new LeasePreviewDto(
            LeaseMoney.Rate(measured.DiscountRatePercent),
            LeaseMoney.Text(measured.PaymentAmount),
            LeaseMoney.Text(measured.Liability),
            LeaseMoney.Text(measured.RightOfUse),
            LeaseMoney.Text(measured.TotalUndiscounted),
            measured.EndPeriodNumber,
            [.. measured.Lines.Select(line => mapper.Map<LeaseLineDto>(line) with { Id = null, ScheduleVersionId = null })]);
    }
}
