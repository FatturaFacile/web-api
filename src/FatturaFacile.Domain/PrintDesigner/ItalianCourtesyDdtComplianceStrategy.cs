// <copyright file="ItalianCourtesyDdtComplianceStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>
/// Italian fiscal and transport rules. FatturaPA courtesy copy: the legal disclaimer in the protected footer of every page, the SDI recipient code
/// and PEC, the VAT nature code (N1-N7) and the split payment and virtual stamp duty notices. DDT (DPR 472/1996): the cause of the transport, the
/// appearance of the goods, the number of packages, gross and net weight, the start date and time, the carriage terms (porto) and the carrier, driver
/// and recipient signature boxes.
/// </summary>
public sealed partial class ItalianCourtesyDdtComplianceStrategy : IPrintLayoutComplianceStrategy
{
    /// <summary>The legal text printed on the courtesy copy of an electronic invoice; it stays in Italian in every language.</summary>
    public const string Disclaimer = "Copia di cortesia della fattura elettronica. L'originale fiscale è disponibile nel cassetto fiscale dell'Agenzia delle Entrate / SDI";

    /// <summary>The binding that prints the disclaimer.</summary>
    public const string DisclaimerBinding = "Legal.CourtesyDisclaimer";

    private const double Tolerance = 0.01;

    private static readonly string[] CourtesyFields = ["Document.Customer.SdiCode", "Document.Customer.Pec", "Legal.SplitPaymentNotice", "Legal.StampDutyNotice"];
    private static readonly string[] NaturaFields = ["Line.Natura", "Vat.Natura"];
    private static readonly string[] DdtFields =
    [
        "Transport.Reason", "Transport.GoodsAppearance", "Transport.PackagesCount", "Transport.GrossWeight", "Transport.NetWeight", "Transport.StartDateTime", "Transport.Port",
    ];

    private static readonly string[] DdtSignatures = ["carrier", "driver", "recipient"];

    /// <inheritdoc/>
    public string Name => "it_fattura_pa_courtesy_copy_ddt";

    [GeneratedRegex("<[^>]*>", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Tags { get; }

    [GeneratedRegex(@"\s+", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Spaces { get; }

    /// <inheritdoc/>
    public bool Supports(PrintComplianceContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Zone(PrintZoneTypes.ItalianCourtesyFooter) is not null || IsDdt(context);
    }

    /// <inheritdoc/>
    public IReadOnlyList<PrintLayoutViolation> Check(PrintComplianceContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var violations = new List<PrintLayoutViolation>();
        if (context.Zone(PrintZoneTypes.ItalianCourtesyFooter) is not null)
        {
            violations.AddRange(CheckCourtesyCopy(context));
        }

        if (IsDdt(context))
        {
            violations.AddRange(CheckDdt(context));
        }

        return violations;
    }

    private static bool IsDdt(PrintComplianceContext context) => string.Equals(context.DocumentType, PrintDocumentTypes.DeliveryNoteDdt, StringComparison.Ordinal);

    private static List<PrintLayoutViolation> CheckCourtesyCopy(PrintComplianceContext context)
    {
        const string zone = PrintZoneTypes.ItalianCourtesyFooter;
        var violations = new List<PrintLayoutViolation>();
        var paths = PrintLayoutWalker.BoundPaths(context.Layout);
        var limit = context.Page.Height - PrintZoneTypes.CourtesyFooterHeightMm;
        var seen = false;
        foreach (var element in context.Elements().Where(CarriesDisclaimer))
        {
            seen = true;
            if (element.AbsoluteY < limit - Tolerance)
            {
                violations.Add(PrintLayoutViolation.ErrorIn("courtesy_disclaimer_outside_zone", element.Id, zone, ("limit", limit)).At(element.AbsoluteX, element.AbsoluteY, element.Width, element.Height, limit));
            }

            var region = PrintLayoutJson.GetText(element.Raw, "region");
            var repeat = PrintLayoutJson.GetText(element.Raw, "repeat");
            if (!string.Equals(region.Length == 0 ? "body" : region, "footer", StringComparison.Ordinal) && !string.Equals(repeat.Length == 0 ? "first" : repeat, "all", StringComparison.Ordinal))
            {
                violations.Add(PrintLayoutViolation.ErrorIn("courtesy_disclaimer_not_repeated", element.Id, zone));
            }
        }

        if (!seen)
        {
            violations.Add(PrintLayoutViolation.ErrorInZone("courtesy_disclaimer_missing", zone));
        }

        violations.AddRange(CourtesyFields.Where(field => !paths.Contains(field, StringComparer.Ordinal))
            .Select(field => PrintLayoutViolation.ErrorInZone("courtesy_field_missing", zone, ("field", field))));
        if (!NaturaFields.Any(field => paths.Contains(field, StringComparer.Ordinal)))
        {
            violations.Add(PrintLayoutViolation.ErrorInZone("courtesy_natura_missing", zone, ("fields", string.Join(", ", NaturaFields))));
        }

        return violations;
    }

    private static List<PrintLayoutViolation> CheckDdt(PrintComplianceContext context)
    {
        var violations = new List<PrintLayoutViolation>();
        var paths = PrintLayoutWalker.BoundPaths(context.Layout);
        violations.AddRange(DdtFields.Where(field => !paths.Contains(field, StringComparer.Ordinal))
            .Select(field => PrintLayoutViolation.Error("ddt_field_missing", ("field", field))));
        var roles = PrintLayoutWalker.OfType(context.Layout, "signature_box").Select(box => PrintLayoutJson.GetText(box.Raw, "role")).ToList();
        violations.AddRange(DdtSignatures.Where(role => !roles.Contains(role, StringComparer.Ordinal))
            .Select(role => PrintLayoutViolation.Error("ddt_signature_missing", ("role", role))));
        return violations;
    }

    private static bool CarriesDisclaimer(PrintLayoutElement element)
    {
        var content = PrintLayoutJson.GetText(element.Raw, "content");
        if (content.Contains("{{" + DisclaimerBinding + "}}", StringComparison.Ordinal) || content.Contains("{{ " + DisclaimerBinding + " }}", StringComparison.Ordinal))
        {
            return true;
        }

        var bound = PrintLayoutJson.GetString(element.Raw, "binding") is { } binding && string.Equals(binding.Trim('{', '}', ' '), DisclaimerBinding, StringComparison.Ordinal);
        return bound || Normalise(Tags.Replace(content, string.Empty)).Contains(Normalise(Disclaimer), StringComparison.Ordinal);
    }

    private static string Normalise(string text) =>
        Spaces.Replace(text.Trim().Replace('’', '\'').Replace('`', '\''), " ").ToLowerInvariant();
}
