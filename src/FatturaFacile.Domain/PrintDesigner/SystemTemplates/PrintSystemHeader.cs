// <copyright file="PrintSystemHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.Domain.PrintDesigner.SystemTemplates;

/// <summary>The blocks the A4 commercial templates share: the logo and the company at the top, the address of the customer and the document data.</summary>
public static class PrintSystemHeader
{
    /// <summary>Gets the page counter, the logo, the brand name, the company, the customer address and the document data block.</summary>
    /// <param name="withCustomerIds">Whether the tax identifiers of the customer are printed under the document data.</param>
    /// <returns>The elements.</returns>
    public static IReadOnlyList<JsonObject> Blocks(bool withCustomerIds)
    {
        var meta = "{{Caption.Number}}: {{Document.Number}}\n{{Caption.Date}}: {{Document.Date}}\n{{Caption.DueDate}}: {{Document.DueDate}}";
        if (withCustomerIds)
        {
            meta += "\n{{Caption.VatNumber}}: {{Document.Customer.VatNumber}}\n{{Caption.SdiCode}}: {{Document.Customer.SdiCode}}  {{Caption.Pec}}: {{Document.Customer.Pec}}";
        }

        return
        [
            PageNumber("page_number", 175d, 4d, 20d),
            Image("logo", new PrintArea(15d, 10d, 50d, 20d), "Brand.Logo"),
            Text("brand_name", new PrintArea(15d, 10d, 100d, 8d), "{{Brand.Name}}", 14d, bold: true).VisibleIf("not Brand.Logo"),
            Text("company", new PrintArea(120d, 10d, 75d, 24d), "{{Company.Name}}\n{{Company.Address}}\n{{Company.Zip}} {{Company.City}}\n{{Company.VatNumber}}", 9d, align: "right"),
            Text("customer", new PrintArea(120d, 45d, 75d, 22d), "{{Document.Customer.Name}}\n{{Document.Customer.Address}}\n{{Document.Customer.Zip}} {{Document.Customer.City}}\n{{Document.Customer.Country}}", 10d),
            Text("meta", new PrintArea(15d, 45d, 100d, withCustomerIds ? 22d : 16d), meta, 9d),
        ];
    }
}
