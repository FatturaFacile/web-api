// <copyright file="GetIntrastatCodesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="GetIntrastatCodesQuery"/>.</summary>
public sealed class GetIntrastatCodesQueryHandler : IRequestHandler<GetIntrastatCodesQuery, IntrastatCodesDto>
{
    /// <inheritdoc/>
    public Task<IntrastatCodesDto> Handle(GetIntrastatCodesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new IntrastatCodesDto
        {
            Flows = IntrastatFlows.All,
            Periodicities = IntrastatPeriodicities.All,
            Statuses = IntrastatDeclarationStatuses.All,
            SupplyKinds = IntrastatSupplyKinds.All,
            Sections = IntrastatSections.All,
            ContentCodes = IntrastatCodes.ContentCodes,
            SpecialCaseCodes = IntrastatCodes.SpecialCaseCodes,
            TransactionNatures = IntrastatCodes.TransactionNatures,
            TriangularNatureLetters = IntrastatCodes.TriangularNatureLetters,
            DeliveryTermGroups = IntrastatCodes.DeliveryTermGroups,
            TransportModes = IntrastatCodes.TransportModes,
            SupplyModes = IntrastatCodes.SupplyModes,
            PaymentMethods = IntrastatCodes.PaymentMethods,
            TransactionNatureColumnB = IntrastatCodes.TransactionNatureColumnB,
            NotReportedTransactionNatures = IntrastatCodes.NotReportedTransactionNatures,
            MemberStateVatLengths = IntrastatCountries.VatLengths,
            SimplifiedCombinedNomenclatureCode = IntrastatCodes.SimplifiedCombinedNomenclatureCode,
        });
    }
}
