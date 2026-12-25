// <copyright file="SaveOwnershipNodeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="SaveOwnershipNodeCommand"/>.</summary>
/// <param name="nodes">The nodes.</param>
/// <param name="directory">The directory.</param>
/// <param name="views">The views.</param>
/// <param name="nodeViews">The nodeViews.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class SaveOwnershipNodeCommandHandler(IRepository<OwnershipNode> nodes, ConsolidationTenantDirectory directory, PerimeterViews views, OwnershipNodeViews nodeViews, PerimeterAuditor auditor, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveOwnershipNodeCommand, NodeDto>
{
    /// <inheritdoc/>
    public Task<NodeDto> Handle(SaveOwnershipNodeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SaveOwnershipNodeCommand request, OwnershipNode node, bool creating)
    {
        node.ParentNodeId = request.ParentNodeId.Or(node.ParentNodeId);
        node.Code = request.Code.Or(node.Code)!;
        node.Name = request.Name.Or(node.Name)!;
        node.CompanyTenantId = request.CompanyTenantId.Or(node.CompanyTenantId);
        node.Country = request.Country.Or(node.Country)!.ToUpperInvariant();
        node.FunctionalCurrency = request.FunctionalCurrency.Or(node.FunctionalCurrency)!;
        node.DirectOwnershipPct = request.DirectOwnershipPct.Or(node.DirectOwnershipPct) ?? 100m;
        var suggested = node.DirectOwnershipPct > 50m ? GroupConsolidationVocabulary.MethodFull : GroupConsolidationVocabulary.MethodEquity;
        node.ConsolidationMethod = request.ConsolidationMethod.Or(fallback: null) ?? (creating ? suggested : node.ConsolidationMethod);
        node.AcquisitionDate = request.AcquisitionDate.Or(node.AcquisitionDate);
        node.AcquisitionCost = request.AcquisitionCost.Or(fallback: null) ?? node.AcquisitionCost;
        node.NetEquityAtAcquisition = request.NetEquityAtAcquisition.Or(fallback: null) ?? node.NetEquityAtAcquisition;
        node.FairValueStepup = request.FairValueStepup.Or(fallback: null) ?? node.FairValueStepup;
        node.GoodwillPolicy = request.GoodwillPolicy.Or(fallback: null) ?? node.GoodwillPolicy;
        node.GoodwillAmortizationYears = string.Equals(node.GoodwillPolicy, GroupConsolidationVocabulary.GoodwillAmortize, StringComparison.Ordinal)
            ? request.GoodwillAmortizationYears.Or(node.GoodwillAmortizationYears) ?? 5
            : null;
        node.TaxRatePct = request.TaxRatePct.Or(fallback: null) ?? node.TaxRatePct;
    }

    private async Task<NodeDto> HandleCoreAsync(SaveOwnershipNodeCommand request, CancellationToken cancellationToken)
    {
        var existing = request.NodeId is { } id ? await nodeViews.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var perimeter = await views.RequireOpenAsync(existing?.PerimeterId ?? request.PerimeterId!.Value, cancellationToken).ConfigureAwait(false);
        var node = existing ?? new OwnershipNode
        {
            PerimeterId = perimeter.Id,
            GoodwillPolicy = string.Equals(perimeter.AccountingStandard, GroupConsolidationVocabulary.StandardIfrs, StringComparison.Ordinal)
                ? GroupConsolidationVocabulary.GoodwillImpairmentOnly
                : GroupConsolidationVocabulary.GoodwillAmortize,
        };
        Apply(request, node, creating: existing is null);
        await EnsureValidAsync(request, node, cancellationToken).ConfigureAwait(false);

        if (existing is null)
        {
            await nodes.AddAsync(node, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            nodes.Update(node);
        }

        PerimeterViews.Invalidate(perimeter);
        var action = existing is null ? "node_created" : "node_updated";
        await auditor.RecordAsync(perimeter.Id, action, new { code = node.Code, name = node.Name }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var all = await nodeViews.ListAsync(perimeter.Id, cancellationToken).ConfigureAwait(false);
        return all.First(n => n.Id == node.Id);
    }

    private async Task EnsureValidAsync(SaveOwnershipNodeCommand request, OwnershipNode node, CancellationToken cancellationToken)
    {
        var siblings = await nodes.ListAsync(n => n.PerimeterId == node.PerimeterId && n.Id != node.Id, cancellationToken).ConfigureAwait(false);
        if (node.ParentNodeId is { } parentId)
        {
            if (parentId != node.Id && !siblings.Any(n => n.Id == parentId))
            {
                throw GroupConsolidationErrors.ParentNotFound();
            }

            if (new OwnershipTree([.. siblings, node]).HasCycle(node.Id))
            {
                throw GroupConsolidationErrors.OwnershipCycle();
            }
        }

        if (siblings.Any(n => string.Equals(n.Code, node.Code, StringComparison.Ordinal)))
        {
            throw GroupConsolidationErrors.NodeCodeTaken();
        }

        if (request.CompanyTenantId.Or(fallback: null) is { } company)
        {
            if (!await directory.IsAccessibleAsync(company, cancellationToken).ConfigureAwait(false))
            {
                throw GroupConsolidationErrors.CompanyNotFound();
            }

            if (siblings.Any(n => n.CompanyTenantId == company))
            {
                throw RequestValidationException.ForField("company_tenant_id", "The company is already an entity of this perimeter.");
            }
        }
    }
}
