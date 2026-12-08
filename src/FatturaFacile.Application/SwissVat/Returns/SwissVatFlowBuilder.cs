// <copyright file="SwissVatFlowBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Derives the declaration flow of a return (prepare, validate, finalize, export) from the return and its export history.
/// </summary>
public static class SwissVatFlowBuilder
{
    /// <summary>
    /// The status of a step that is done.
    /// </summary>
    public const string Completed = "completed";

    /// <summary>
    /// The status of the first step that is not done.
    /// </summary>
    public const string Current = "current";

    /// <summary>
    /// The status of a later step that is not done.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// Builds the flow.
    /// </summary>
    /// <param name="swissReturn">The return.</param>
    /// <param name="exports">The export history of the return.</param>
    /// <returns>The flow.</returns>
    public static SwissVatFlowDto Build(SwissVatReturn swissReturn, IEnumerable<SwissVatXmlExport> exports)
    {
        ArgumentNullException.ThrowIfNull(swissReturn);
        ArgumentNullException.ThrowIfNull(exports);
        (string Step, bool Done)[] states =
        [
            ("prepare", !string.Equals(swissReturn.Status, SwissVatVocabulary.ReturnDraft, StringComparison.Ordinal)),
            ("validate", swissReturn.QuadraturaPassed),
            ("finalize", swissReturn.IsLocked),
            ("export", exports.Any(static e => e.XsdValid && e.QuadraturaPassed)),
        ];

        string? current = null;
        List<SwissVatFlowStepDto> steps = [];
        foreach (var (step, done) in states)
        {
            var open = current is null ? Current : Pending;
            steps.Add(new SwissVatFlowStepDto(step, done ? Completed : open, done));
            current ??= done ? null : step;
        }

        var boxes = SwissVatReturnJson.Document(swissReturn.AfcBoxesJson, "{}");
        var form = boxes.TryGetProperty("form", out var value) ? value.GetString() : null;
        return new SwissVatFlowDto(swissReturn.Id, swissReturn.PeriodLabel, form, swissReturn.Status, current, NextAction(current), steps);
    }

    /// <summary>
    /// The action of a step; the validate step is only open while the quadratura fails, so its action is a new calculation.
    /// </summary>
    /// <param name="step">The open step, if any.</param>
    /// <returns>The action, if any.</returns>
    private static string? NextAction(string? step) => step switch
    {
        "prepare" => "calculate",
        "validate" => "recalculate",
        "finalize" => "finalize",
        "export" => "export-xml",
        _ => null,
    };
}
