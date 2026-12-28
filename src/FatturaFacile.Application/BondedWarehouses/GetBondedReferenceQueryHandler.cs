// <copyright file="GetBondedReferenceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="GetBondedReferenceQuery"/>.
/// </summary>
public sealed class GetBondedReferenceQueryHandler : IRequestHandler<GetBondedReferenceQuery, BondedReferenceDto>
{
    /// <inheritdoc/>
    public Task<BondedReferenceDto> Handle(GetBondedReferenceQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new BondedReferenceDto(
            BondedWarehouseVocabulary.RegimeTypes,
            BondedWarehouseVocabulary.WarehouseSubtypes,
            BondedWarehouseVocabulary.AeoStatuses,
            BondedWarehouseVocabulary.DeclarationTypes,
            BondedWarehouseVocabulary.CustomsStatuses,
            BondedWarehouseVocabulary.DischargeTypes,
            BondedWarehouseVocabulary.AllocationMethods,
            BondedWarehouseVocabulary.UsualHandlingOperations,
            BondedWarehouseVocabulary.CguReferenceTypes,
            BondedWarehouseVocabulary.CguDirections,
            BondedWarehouseVocabulary.VatMovementTypes,
            BondedWarehouseVocabulary.SdiDocumentTypes,
            BondedWarehouseVocabulary.AuditTypes,
            BondedWarehouseVocabulary.DiscrepancyStatuses,
            BondedWarehouseVocabulary.Currencies));
}
