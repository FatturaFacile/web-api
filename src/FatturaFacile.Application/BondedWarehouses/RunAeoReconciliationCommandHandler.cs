// <copyright file="RunAeoReconciliationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="RunAeoReconciliationCommand"/>: compares the physical stock with the MRN lots, checks the guarantee
/// thresholds, flags usual handling left open and logs the security checks of partners (Art. 39 CDU).
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="lots">The lots.</param>
/// <param name="movements">The discharge movements.</param>
/// <param name="audits">The audit log.</param>
/// <param name="stock">The warehouse stock.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunAeoReconciliationCommandHandler(
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IRepository<BondedMrnLot> lots,
    IRepository<CustomsDischargeMovement> movements,
    IRepository<AeoComplianceAudit> audits,
    WarehouseStockReader stock,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IMapper mapper,
    IPublisher publisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RunAeoReconciliationCommand, AeoReconciliationDto>
{
    private const int UsualHandlingMaxDays = 30;

    /// <inheritdoc/>
    public Task<AeoReconciliationDto> Handle(RunAeoReconciliationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string PhysicalFinding(decimal difference, string status) => status switch
    {
        BondedWarehouseVocabulary.DiscrepancyMatched => "book_matches_physical",
        _ => difference < 0m ? "physical_shortfall" : "physical_surplus",
    };

    private static AeoComplianceAudit Threshold(CustomsWarehouseAuthorization authorization)
    {
        var status = ComplianceClassifier.CguThreshold(authorization.UtilizationPercent);
        var matched = string.Equals(status, BondedWarehouseVocabulary.DiscrepancyMatched, StringComparison.Ordinal);
        return new AeoComplianceAudit
        {
            AuditType = BondedWarehouseVocabulary.AuditCgu,
            DiscrepancyStatus = status,
            Findings = status switch
            {
                BondedWarehouseVocabulary.DiscrepancyCritical => "cgu_utilization_critical",
                BondedWarehouseVocabulary.DiscrepancyMinor => "cgu_utilization_warning",
                _ => "cgu_utilization_ok",
            },
            CorrectiveAction = matched ? null : "increase_guarantee_or_discharge_stock",
        };
    }

    private static AeoComplianceAudit Partner(PartnerCheckInput check)
    {
        var verified = check.SecuritySealVerified == true;
        var certified = !string.Equals(check.PartnerAeoStatus, BondedWarehouseVocabulary.AeoNone, StringComparison.Ordinal);
        var (status, finding) = (verified, certified) switch
        {
            (false, _) => (BondedWarehouseVocabulary.DiscrepancyCritical, "seal_not_verified"),
            (true, false) => (BondedWarehouseVocabulary.DiscrepancyMinor, "partner_without_aeo"),
            _ => (BondedWarehouseVocabulary.DiscrepancyMatched, "partner_secure"),
        };
        return new AeoComplianceAudit
        {
            AuditType = BondedWarehouseVocabulary.AuditPartner,
            PartnerOrCarrierName = check.PartnerOrCarrierName,
            PartnerAeoStatus = check.PartnerAeoStatus,
            SecuritySealVerified = verified,
            DiscrepancyStatus = status,
            Findings = check.Findings ?? finding,
            CorrectiveAction = check.CorrectiveAction,
        };
    }

    private async Task<AeoReconciliationDto> HandleCoreAsync(RunAeoReconciliationCommand request, CancellationToken cancellationToken)
    {
        var authorization = await authorizations.GetByIdAsync(request.AuthorizationId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false)
            ?? throw BondedWarehouseErrors.UnknownReference("authorization_id");
        if (string.Equals(authorization.RegimeType, BondedWarehouseVocabulary.VatDepot, StringComparison.Ordinal))
        {
            throw BondedWarehouseErrors.RegimeNotCustomsWarehouse();
        }

        var date = request.AuditDate ?? DateOnly.FromDateTime(clock.UtcNow);
        var id = authorization.Id;
        var open = await lots.ListAsync(
            l => l.AuthorizationId == id && l.CustomsStatus != BondedWarehouseVocabulary.StatusFullyDischarged,
            cancellationToken).ConfigureAwait(false);
        var written = new List<AeoComplianceAudit>();
        written.AddRange(await PhysicalAsync(authorization.WarehouseId, open, cancellationToken).ConfigureAwait(false));
        written.Add(Threshold(authorization));
        written.AddRange(await UsualHandlingAsync(open, date, cancellationToken).ConfigureAwait(false));
        written.AddRange((request.PartnerChecks ?? []).Select(Partner));

        foreach (var audit in written)
        {
            audit.AuthorizationId = authorization.Id;
            audit.AuditDate = date;
            audit.AuditorUserId = currentUser.UserId;
            await audits.AddAsync(audit, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        int Count(string status) => written.Count(a => string.Equals(a.DiscrepancyStatus, status, StringComparison.Ordinal));
        var critical = Count(BondedWarehouseVocabulary.DiscrepancyCritical);
        await publisher.Publish(new AeoReconciliationCompletedNotification(authorization.Id, written.Count, critical), cancellationToken)
            .ConfigureAwait(false);
        return new AeoReconciliationDto(
            mapper.Map<List<AeoAuditDto>>(written),
            critical,
            Count(BondedWarehouseVocabulary.DiscrepancyMinor),
            Count(BondedWarehouseVocabulary.DiscrepancyMatched),
            authorization.UtilizationPercent);
    }

    private async Task<IReadOnlyList<AeoComplianceAudit>> PhysicalAsync(
        Guid warehouseId,
        IReadOnlyList<BondedMrnLot> open,
        CancellationToken cancellationToken)
    {
        var book = open.GroupBy(l => l.ProductId).ToDictionary(g => g.Key, g => g.Sum(l => l.RemainingQuantity));
        var physical = await stock.OnHandAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        var result = new List<AeoComplianceAudit>();
        foreach (var productId in book.Keys.Union(physical.Keys).Order())
        {
            var bonded = Math.Round(book.GetValueOrDefault(productId), 4, MidpointRounding.AwayFromZero);
            var onHand = Math.Round(physical.GetValueOrDefault(productId), 4, MidpointRounding.AwayFromZero);

            // Stock that is not under customs supervision is no finding: only a shortfall or a surplus of bonded goods is.
            if (bonded <= 0m && onHand > 0m && !book.ContainsKey(productId))
            {
                continue;
            }

            var status = ComplianceClassifier.Variance(onHand, bonded);
            result.Add(new AeoComplianceAudit
            {
                AuditType = BondedWarehouseVocabulary.AuditPhysical,
                ProductId = productId,
                WmsPhysicalQuantity = onHand,
                CustomsLedgerQuantity = bonded,
                DiscrepancyQuantity = onHand - bonded,
                DiscrepancyStatus = status,
                Findings = PhysicalFinding(onHand - bonded, status),
            });
        }

        return result;
    }

    private async Task<IReadOnlyList<AeoComplianceAudit>> UsualHandlingAsync(
        IReadOnlyList<BondedMrnLot> open,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var handled = open
            .Where(l => string.Equals(l.CustomsStatus, BondedWarehouseVocabulary.StatusUsualHandling, StringComparison.Ordinal))
            .ToList();
        var ids = handled.ConvertAll(l => l.Id);
        var moved = await movements.ListAsync(m => ids.Contains(m.MrnLotId), cancellationToken).ConfigureAwait(false);
        return handled.ConvertAll(lot =>
        {
            var dates = moved.Where(m => m.MrnLotId == lot.Id).Select(m => m.DischargeDate).ToList();
            var late = dates.Count > 0 && date.DayNumber - dates.Max().DayNumber > UsualHandlingMaxDays;
            return new AeoComplianceAudit
            {
                AuditType = BondedWarehouseVocabulary.AuditHandling,
                MrnLotId = lot.Id,
                ProductId = lot.ProductId,
                CustomsLedgerQuantity = lot.RemainingQuantity,
                DiscrepancyStatus = late ? BondedWarehouseVocabulary.DiscrepancyMinor : BondedWarehouseVocabulary.DiscrepancyMatched,
                Findings = late ? "usual_handling_open_too_long" : "usual_handling_in_progress",
                CorrectiveAction = late ? "close_usual_handling" : null,
            };
        });
    }
}
