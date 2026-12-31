// <copyright file="MrnProposalConfirmer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Registers a pending proposal as an MRN lot of the chosen authorization. The caller saves.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="registrar">The lot registrar.</param>
public sealed class MrnProposalConfirmer(IRepository<CustomsWarehouseAuthorization> authorizations, BondedMrnLotRegistrar registrar)
{
    /// <summary>Confirms a tracked proposal.</summary>
    /// <param name="proposal">The proposal.</param>
    /// <param name="choices">The choices of the warehouse keeper.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new lot, not yet saved.</returns>
    public Task<BondedMrnLot> ConfirmAsync(BondedMrnLotProposal proposal, ProposalOverrides choices, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        ArgumentNullException.ThrowIfNull(choices);
        return ConfirmCoreAsync(proposal, choices, cancellationToken);
    }

    private async Task<BondedMrnLot> ConfirmCoreAsync(BondedMrnLotProposal proposal, ProposalOverrides choices, CancellationToken cancellationToken)
    {
        if (!string.Equals(proposal.Status, BondedWarehouseVocabulary.ProposalPending, StringComparison.Ordinal))
        {
            throw BondedWarehouseErrors.ProposalNotPending();
        }

        var quantity = choices.Quantity ?? proposal.SuggestedQuantity ?? 0m;
        if (quantity <= 0m)
        {
            throw BondedWarehouseErrors.ProposalQuantityRequired();
        }

        var productId = choices.ProductId ?? proposal.ProductId ?? throw BondedWarehouseErrors.ProposalProductRequired();
        var authorization = await authorizations.GetByIdAsync(choices.AuthorizationId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false)
            ?? throw BondedWarehouseErrors.UnknownReference("authorization_id");
        var declaration = authorization.RegimeType switch
        {
            BondedWarehouseVocabulary.CduPrivate7100 => BondedWarehouseVocabulary.Im7,
            BondedWarehouseVocabulary.SwissOzl or BondedWarehouseVocabulary.SwissZollfreilager => BondedWarehouseVocabulary.PassarImport,
            _ => BondedWarehouseVocabulary.T1,
        };
        var lot = await registrar.RegisterAsync(
            new BondedMrnLotInput(
                authorization.Id,
                proposal.Mrn,
                proposal.MrnItemNumber,
                declaration,
                proposal.EntryDate,
                productId,
                choices.WmsLotId,
                proposal.TaricHsCode,
                choices.CountryOfOrigin ?? proposal.CountryOfOrigin,
                PreferentialOrigin: false,
                PreferentialAgreementCode: null,
                quantity,
                choices.UnitOfMeasure ?? "PCE",
                proposal.NetWeightKg,
                proposal.GrossWeightKg,
                proposal.CustomsStatisticalValue,
                choices.DutyRatePercent ?? proposal.DutyRatePercent ?? 0m,
                choices.VatRatePercent ?? 0m,
                SuspendedDutyAmount: null,
                SuspendedVatAmount: null),
            cancellationToken).ConfigureAwait(false);
        proposal.Status = BondedWarehouseVocabulary.ProposalRegistered;
        proposal.BondedMrnLotId = lot.Id;
        proposal.FailureReason = null;
        return lot;
    }
}
