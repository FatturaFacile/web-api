// <copyright file="SwissVatXmlPreparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Builds the SuisseTax eCH-0217 document of a stored return and validates it (schema, UID-MWST and quadratura).
/// </summary>
/// <param name="configProvider">The Swiss VAT configuration provider.</param>
/// <param name="taxpayer">The taxpayer identity.</param>
/// <param name="quadraturaTranslator">The translator of the quadratura report.</param>
/// <param name="translator">The translator.</param>
public sealed class SwissVatXmlPreparer(
    SwissVatConfigProvider configProvider,
    SwissVatTaxpayer taxpayer,
    SwissVatQuadraturaTranslator quadraturaTranslator,
    ITranslator translator)
{
    /// <summary>
    /// Gives the name of the export file of a return.
    /// </summary>
    /// <param name="periodLabel">The period.</param>
    /// <returns>The file name.</returns>
    public static string FileName(string periodLabel) => "suissetax-ech0217-" + periodLabel + ".xml";

    /// <summary>
    /// Builds and validates the document.
    /// </summary>
    /// <param name="swissReturn">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, its validation and the quadratura report.</returns>
    public Task<SwissVatXmlDocument> PrepareAsync(SwissVatReturn swissReturn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(swissReturn);
        return PrepareCoreAsync(swissReturn, cancellationToken);
    }

    private async Task<SwissVatXmlDocument> PrepareCoreAsync(SwissVatReturn swissReturn, CancellationToken cancellationToken)
    {
        var settings = await configProvider.ValuesAsync(cancellationToken).ConfigureAwait(false);
        var tenant = await taxpayer.FindAsync(cancellationToken).ConfigureAwait(false);
        var uid = SwissVatTaxpayer.Uid(settings, tenant);
        var result = SwissVatReturnJson.ToResult(swissReturn);
        var quadratura = await quadraturaTranslator
            .TranslateAsync(SwissVatQuadraturaValidator.Validate(result, uid), cancellationToken)
            .ConfigureAwait(false);
        var boxes = SwissVatReturnJson.Document(swissReturn.AfcBoxesJson, "{}");
        var form = boxes.TryGetProperty("form", out var value) ? value.GetString() : null;
        var xml = SuisseTaxXmlBuilder.Build(result, uid, SwissVatTaxpayer.Name(tenant), swissReturn.QuadraturaPassed, form, swissReturn.Currency);
        var texts = await TextsAsync(settings.UidMwst, cancellationToken).ConfigureAwait(false);
        return new SwissVatXmlDocument(xml, SuisseTaxXsdValidator.ValidateAll(xml, settings.UidMwst, quadratura, texts), quadratura);
    }

    private async Task<SwissVatValidationTexts> TextsAsync(string? uid, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["uid"] = uid };
        var missing = await translator.TranslateAsync("swiss_vat.errors.uid_mwst_missing", cancellationToken: cancellationToken).ConfigureAwait(false);
        var checksum = await translator.TranslateAsync("swiss_vat.errors.uid_mwst_checksum_invalid", locale: null, parameters, cancellationToken).ConfigureAwait(false);
        return new SwissVatValidationTexts(
            missing ?? SwissVatValidationTexts.English.UidMissing,
            checksum ?? SwissVatValidationTexts.English.UidChecksumInvalid);
    }
}
