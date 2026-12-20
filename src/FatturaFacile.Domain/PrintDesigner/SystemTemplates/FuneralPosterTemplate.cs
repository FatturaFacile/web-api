// <copyright file="FuneralPosterTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.Domain.PrintDesigner.SystemTemplates;

/// <summary>The A4 funeral poster: the name, the date and the message of the family in large type.</summary>
public static class FuneralPosterTemplate
{
    /// <summary>Builds the template.</summary>
    /// <returns>The template.</returns>
    public static PrintSystemTemplateDefinition Build() => new(
        PrintSystemTemplateCatalog.FuneralPoster,
        PrintDocumentTypes.FuneralPoster,
        PrintPageSizes.A4,
        PrintOrientations.Portrait,
        CustomWidthMm: null,
        CustomHeightMm: null,
        Layout(
            Text("company", new PrintArea(15d, 20d, 180d, 8d), "{{Company.Name}}", 12d, align: "center"),
            Divider("rule_top", 40d, 32d, 130d),
            Text("name", new PrintArea(15d, 80d, 180d, 34d), "{{Document.Customer.Name}}", 36d, bold: true, align: "center"),
            Text("date", new PrintArea(15d, 122d, 180d, 10d), "{{Document.Date}}", 18d, align: "center"),
            RichText("message", new PrintArea(20d, 145d, 170d, 70d), "{{Document.Notes}}", 16d, "center"),
            Divider("rule_bottom", 40d, 228d, 130d),
            Text("city", new PrintArea(15d, 236d, 180d, 8d), "{{Document.Customer.City}}", 12d, align: "center")),
        []);
}
