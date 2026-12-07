// <copyright file="SwissVatFlowBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Works out the filing flow of a Swiss VAT return from its status: calculate, review the reverse-charge entries, pass the
/// quadratura checks, export the XML, validate it, finalize and submit.
/// </summary>
public static class SwissVatFlowBuilder
{
    private const string Done = "done";
    private const string Pending = "pending";

    /// <summary>
    /// Builds the flow of a return.
    /// </summary>
    /// <param name="swissReturn">The return.</param>
    /// <param name="pendingEntries">The number of reverse-charge entries of the period that await a decision.</param>
    /// <param name="exportCount">The number of XML exports of the return.</param>
    /// <returns>The flow.</returns>
    public static SwissVatFlowDto Build(SwissVatReturn swissReturn, int pendingEntries, int exportCount)
    {
        ArgumentNullException.ThrowIfNull(swissReturn);
        var calculated = !string.Equals(swissReturn.Status, SwissVatVocabulary.ReturnDraft, StringComparison.Ordinal);
        var validated = swissReturn.IsLocked || string.Equals(swissReturn.Status, SwissVatVocabulary.ReturnValidated, StringComparison.Ordinal);
        IReadOnlyList<SwissVatFlowStepDto> steps =
        [
            Step("calculate", calculated),
            Step("bezugsteuer_review", pendingEntries == 0),
            Step("quadratura", swissReturn.QuadraturaPassed),
            Step("export_xml", exportCount > 0),
            Step("validate", validated),
            Step("finalize", swissReturn.IsLocked),
            Step("submit", string.Equals(swissReturn.Status, SwissVatVocabulary.ReturnSubmitted, StringComparison.Ordinal)),
        ];
        var current = steps.FirstOrDefault(static s => string.Equals(s.Status, Pending, StringComparison.Ordinal))?.Key;
        var canFinalize = calculated && !swissReturn.IsLocked && swissReturn.QuadraturaPassed && pendingEntries == 0;
        return new SwissVatFlowDto(swissReturn.Id, swissReturn.Status, steps, current, canFinalize, pendingEntries);
    }

    private static SwissVatFlowStepDto Step(string key, bool done) => new(key, done ? Done : Pending);
}
