// <copyright file="DischargeMrnLotsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="DischargeMrnLotsCommand"/>: duties and VAT become due on free circulation, are extinguished on re-export,
/// export or transit, and a usual handling creates no customs debt.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="lots">The lots.</param>
/// <param name="movements">The discharge trail.</param>
/// <param name="declarations">The customs declarations.</param>
/// <param name="stockLots">The stock lots.</param>
/// <param name="guarantee">The guarantee service.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="publisher">The publisher.</param>
public sealed class DischargeMrnLotsCommandHandler(
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IRepository<BondedMrnLot> lots,
    IRepository<CustomsDischargeMovement> movements,
    IRepository<CustomsDeclaration> declarations,
    IRepository<StockLot> stockLots,
    CguGuaranteeService guarantee,
    IUnitOfWork unitOfWork,
    IPublisher publisher)
    : IRequestHandler<DischargeMrnLotsCommand, DischargeResultDto>
{
    /// <inheritdoc/>
    public Task<DischargeResultDto> Handle(DischargeMrnLotsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DischargeLineDto Line(DischargePart part) => new(
        part.Lot.Id,
        part.Lot.MrnNumber,
        part.Lot.MrnItemNumber,
        part.Lot.TaricHsCode,
        part.Lot.CountryOfOrigin,
        part.Lot.EntryDate,
        part.Quantity,
        part.NetWeightKg,
        Math.Max(0m, part.Lot.RemainingQuantity - part.Quantity),
        part.ReleasedCustomsValue,
        part.DutyAmount,
        part.VatAmount,
        part.PaidDutyAmount,
        part.PaidVatAmount,
        part.ExtinguishedDutyAmount,
        part.ExtinguishedVatAmount,
        part.CguReleaseAmount);

    private static DischargeSummaryDto Summarize(
        DischargeMrnLotsCommand request,
        CustomsWarehouseAuthorization authorization,
        IReadOnlyList<DischargePart> plan,
        string? mrn) => new(
        authorization.Id,
        authorization.AuthorizationCode,
        authorization.CustomsOfficeCode,
        request.DischargeType!,
        request.AllocationMethod!,
        request.DischargeDate.GetValueOrDefault(),
        mrn,
        authorization.Currency,
        plan.Sum(p => p.Quantity),
        plan.Sum(p => p.NetWeightKg),
        plan.Sum(p => p.ReleasedCustomsValue),
        plan.Sum(p => p.PaidDutyAmount),
        plan.Sum(p => p.PaidVatAmount),
        plan.Sum(p => p.ExtinguishedDutyAmount),
        plan.Sum(p => p.ExtinguishedVatAmount),
        plan.Sum(p => p.CguReleaseAmount),
        string.Equals(request.DischargeType, BondedWarehouseVocabulary.Im4FreeCirculation, StringComparison.Ordinal),
        request.CustomsProspectusDocumentId,
        plan.Count);

    private async Task<DischargeResultDto> HandleCoreAsync(DischargeMrnLotsCommand request, CancellationToken cancellationToken)
    {
        var authorization = await authorizations.GetByIdAsync(request.AuthorizationId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false)
            ?? throw BondedWarehouseErrors.UnknownReference("authorization_id");
        var date = request.DischargeDate.GetValueOrDefault();
        if (!authorization.IsUsableOn(date))
        {
            throw BondedWarehouseErrors.AuthorizationInactive(authorization.AuthorizationCode);
        }

        if (string.Equals(authorization.RegimeType, BondedWarehouseVocabulary.VatDepot, StringComparison.Ordinal))
        {
            throw BondedWarehouseErrors.RegimeNotCustomsWarehouse();
        }

        if (request.CustomsProspectusDocumentId is { } document
            && !await declarations.AnyAsync(d => d.Id == document, cancellationToken).ConfigureAwait(false))
        {
            throw BondedWarehouseErrors.UnknownReference("customs_prospectus_document_id");
        }

        var plan = await PlanAsync(request, authorization.Id, cancellationToken).ConfigureAwait(false);
        var early = plan.FirstOrDefault(p => date < p.Lot.EntryDate);
        if (early is not null)
        {
            throw BondedWarehouseErrors.DischargeBeforeEntry(early.Lot.MrnNumber);
        }

        var mrn = string.IsNullOrEmpty(request.DischargeMrnNumber) ? null : CustomsCodes.NormalizeMrn(request.DischargeMrnNumber);

        // The lines report the balances before anything is written.
        var lines = plan.Select(Line).ToList();
        var summary = Summarize(request, authorization, plan, mrn);
        if (request.Simulate)
        {
            return new DischargeResultDto(Simulated: true, lines, summary, []);
        }

        var ids = new List<Guid>();
        foreach (var part in plan)
        {
            ids.Add(await PersistAsync(request, authorization, part, mrn, cancellationToken).ConfigureAwait(false));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await publisher.Publish(
            new BondedStockDischargedNotification(authorization.Id, request.DischargeType!, ids, summary.TotalCguReleased),
            cancellationToken).ConfigureAwait(false);
        return new DischargeResultDto(Simulated: false, lines, summary, ids);
    }

    private async Task<IReadOnlyList<DischargePart>> PlanAsync(DischargeMrnLotsCommand request, Guid authorizationId, CancellationToken cancellationToken)
    {
        var fifo = string.Equals(request.AllocationMethod, BondedWarehouseVocabulary.Fifo, StringComparison.Ordinal);
        var allocations = fifo
            ? []
            : (request.Allocations ?? []).Select(a => new DischargeAllocation(a.MrnLotId.GetValueOrDefault(), a.Quantity.GetValueOrDefault(), a.NetWeightKg)).ToList();
        var named = allocations.ConvertAll(a => a.MrnLotId);
        var product = request.ProductId.GetValueOrDefault();
        var found = await lots.ListAsync(
            fifo
                ? l => l.AuthorizationId == authorizationId && l.ProductId == product && l.CustomsStatus != BondedWarehouseVocabulary.StatusFullyDischarged
                : l => l.AuthorizationId == authorizationId && named.Contains(l.Id) && l.CustomsStatus != BondedWarehouseVocabulary.StatusFullyDischarged,
            cancellationToken).ConfigureAwait(false);
        var tracked = new List<BondedMrnLot>(found.Count);
        foreach (var lot in found)
        {
            tracked.Add(await lots.GetByIdAsync(lot.Id, cancellationToken).ConfigureAwait(false) ?? throw BondedWarehouseErrors.LotNotFound());
        }

        var type = request.DischargeType!;
        return fifo
            ? DischargePlanner.Fifo(type, tracked, request.Quantity.GetValueOrDefault())
            : DischargePlanner.Specific(type, tracked, allocations);
    }

    private async Task<Guid> PersistAsync(
        DischargeMrnLotsCommand request,
        CustomsWarehouseAuthorization authorization,
        DischargePart part,
        string? mrn,
        CancellationToken cancellationToken)
    {
        var lot = part.Lot;
        var usual = string.Equals(request.DischargeType, BondedWarehouseVocabulary.UsualHandling, StringComparison.Ordinal);
        var movement = new CustomsDischargeMovement
        {
            AuthorizationId = authorization.Id,
            MrnLotId = lot.Id,
            DischargeType = request.DischargeType!,
            DischargeMrnNumber = mrn,
            DischargeDate = request.DischargeDate.GetValueOrDefault(),
            AllocationMethod = request.AllocationMethod!,
            DischargedQuantity = part.Quantity,
            DischargedNetWeightKg = part.NetWeightKg,
            ReleasedCustomsValue = part.ReleasedCustomsValue,
            PaidDutyAmount = part.PaidDutyAmount,
            PaidVatAmount = part.PaidVatAmount,
            ExtinguishedDutyAmount = part.ExtinguishedDutyAmount,
            ExtinguishedVatAmount = part.ExtinguishedVatAmount,
            CguReleasedAmount = part.CguReleaseAmount,
            UsualHandlingCode = usual ? request.UsualHandlingCode : null,
            UsualHandlingNotes = usual ? request.UsualHandlingNotes : null,
            CustomsProspectusDocumentId = request.CustomsProspectusDocumentId,
        };
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        lot.Revision++;
        if (usual)
        {
            lot.CustomsStatus = BondedWarehouseVocabulary.StatusUsualHandling;
        }
        else
        {
            var grossShare = lot.RemainingQuantity > 0m
                ? Math.Round(lot.RemainingGrossWeightKg * Math.Min(1m, part.Quantity / lot.RemainingQuantity), 3, MidpointRounding.AwayFromZero)
                : 0m;
            lot.RemainingQuantity = Math.Max(0m, lot.RemainingQuantity - part.Quantity);
            var done = lot.RemainingQuantity == 0m;
            lot.RemainingNetWeightKg = done ? 0m : Math.Max(0m, lot.RemainingNetWeightKg - part.NetWeightKg);
            lot.RemainingGrossWeightKg = done ? 0m : Math.Max(0m, lot.RemainingGrossWeightKg - grossShare);
            lot.CguEngagedAmount = done ? 0m : Math.Max(0m, lot.CguEngagedAmount - part.CguReleaseAmount);
            lot.CustomsStatus = done ? BondedWarehouseVocabulary.StatusFullyDischarged : BondedWarehouseVocabulary.StatusPartiallyDischarged;
            await guarantee.ReleaseAsync(authorization, movement.Id, part.DutyAmount, part.VatAmount, part.CguReleaseAmount, cancellationToken).ConfigureAwait(false);
        }

        if (lot.WmsLotId is { } wmsLotId
            && await stockLots.GetByIdAsync(wmsLotId, cancellationToken).ConfigureAwait(false) is { } stockLot)
        {
            stockLot.SetCustomsStatus(lot.CustomsStatus);
        }

        return movement.Id;
    }
}
