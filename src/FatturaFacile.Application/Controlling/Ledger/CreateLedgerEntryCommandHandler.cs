// <copyright file="CreateLedgerEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Ledger;

/// <summary>Handles <see cref="CreateLedgerEntryCommand"/>.</summary>
/// <param name="entries">The postings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateLedgerEntryCommandHandler(IRepository<ControllingLedgerEntry> entries, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateLedgerEntryCommand, LedgerEntryDto>
{
    /// <inheritdoc/>
    public Task<LedgerEntryDto> Handle(CreateLedgerEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerEntryDto> HandleCoreAsync(CreateLedgerEntryCommand request, CancellationToken cancellationToken)
    {
        var date = request.PostingDate.Value!.Value;
        var entry = new ControllingLedgerEntry
        {
            PostingDate = date,
            FiscalYear = date.Year,
            FiscalMonth = date.Month,
            SourceType = ControllingContract.ManualSource,
            AccountCode = request.AccountCode.Value,
            NatureType = request.NatureType.Value!,
            CostCenterId = request.CostCenterId.Value,
            JobId = request.JobId.Value,
            ProductId = request.ProductId.Value,
            ProductFamilyId = request.ProductFamilyId.Value,
            CustomerId = request.CustomerId.Value,
            SalesAgentId = request.SalesAgentId.Value,
            Amount = ControllingMath.Amount(request.Amount.Value!.Value),
            Quantity = ControllingMath.Amount(request.Quantity.Value ?? 0m),
            Description = request.Description.Value,
        };
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LedgerEntryDto>(entry);
    }
}
