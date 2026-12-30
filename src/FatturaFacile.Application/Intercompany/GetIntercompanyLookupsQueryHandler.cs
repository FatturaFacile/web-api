// <copyright file="GetIntercompanyLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyLookupsQuery"/>.
/// </summary>
public sealed class GetIntercompanyLookupsQueryHandler : IRequestHandler<GetIntercompanyLookupsQuery, IntercompanyLookupsDto>
{
    /// <inheritdoc />
    public Task<IntercompanyLookupsDto> Handle(GetIntercompanyLookupsQuery request, CancellationToken cancellationToken)
    {
        var enums = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["mirrorMode"] = IntercompanyVocabulary.MirrorModes,
            ["linkStatus"] = IntercompanyVocabulary.LinkStatuses,
            ["documentType"] = IntercompanyVocabulary.DocumentTypes,
            ["paymentStatus"] = IntercompanyVocabulary.PaymentStatuses,
            ["nettingStatus"] = IntercompanyVocabulary.NettingStatuses,
            ["matchStatus"] = IntercompanyVocabulary.MatchStatuses,
            ["anomalyType"] = IntercompanyVocabulary.AnomalyTypes,
            ["rateType"] = IntercompanyVocabulary.RateTypes,
            ["runStatus"] = IntercompanyVocabulary.RunStatuses,
            ["standard"] = IntercompanyVocabulary.Standards,
            ["partyRole"] = IntercompanyVocabulary.PartyRoles,
            ["syncEvent"] = IntercompanyVocabulary.SyncEvents,
            ["eliminationType"] = [.. ConsolidationVocabulary.AdjustmentTypes, "manual"],
            ["consolidationMethod"] = ConsolidationVocabulary.ConsolidationMethods,
        };
        var standards = IntercompanyVocabulary.Standards.Select(code => new IntercompanyStandardDto
        {
            Code = code,
            NameKey = "intercompany.standard." + code,
            Framework = Framework(code),
        }).ToList();
        return Task.FromResult(new IntercompanyLookupsDto { Enums = enums, Standards = standards });
    }

    private static string Framework(string code) => code switch
    {
        "ifrs10" => "IFRS 10",
        "oic17" => "OIC 17",
        _ => "Swiss GAAP FER 30",
    };
}
