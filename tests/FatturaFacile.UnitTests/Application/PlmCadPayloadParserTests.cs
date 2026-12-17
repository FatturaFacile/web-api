// <copyright file="PlmCadPayloadParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Plm.CadImports;
using FatturaFacile.Application.Plm.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The CAD export formats, the document comparison and the audit trail.</summary>
public sealed class PlmCadPayloadParserTests
{
    [Fact]
    public void Xml_ReadsElementsAndAttributes()
    {
        var parts = CadPayloadParser.Parse(
            "<bom><part code=\"A\" name=\"Alpha\" quantity=\"2\"/><component><item_code>B</item_code><unit_cost>1.5</unit_cost><level>3</level><rohs_compliant>false</rohs_compliant></component></bom>",
            format: null);

        Assert.Equal(["A", "B"], parts.Select(p => p.ItemCode));
        Assert.Equal(2m, parts[0].Quantity);
        Assert.Equal(1.5m, parts[1].UnitCost);
        Assert.Equal(3, parts[1].Level);
        Assert.False(parts[1].RohsCompliant);
    }

    [Theory]
    [InlineData("code,name,qty\nA,\"Plate, \"\"big\"\"\",2", null)]
    [InlineData("part_number;description;quantity\nA;Plate, \"big\";2", "CSV")]
    public void Csv_ReadsBothSeparators(string payload, string? format)
    {
        var part = Assert.Single(CadPayloadParser.Parse(payload, format));

        Assert.Equal("A", part.ItemCode);
        Assert.StartsWith("Plate, ", part.Name, StringComparison.Ordinal);
        Assert.Equal(2m, part.Quantity);
    }

    [Fact]
    public void Step_ReadsProducts()
    {
        var part = Assert.Single(CadPayloadParser.Parse("ISO-10303-21;\n#10=PRODUCT('P-1','Housing','',(#2));", format: null));

        Assert.Equal("Housing", part.Name);
        Assert.Equal("DWG-P-1", part.DrawingNumber);
    }

    [Theory]
    [InlineData("", null, "plm_cad_empty_payload")]
    [InlineData("<bom>", null, "plm_cad_invalid_xml")]
    [InlineData("ISO-10303-21;", "stp", "plm_cad_no_valid_parts")]
    [InlineData("code\n012345678901234567890123456789012345678901234567890", "csv", "plm_cad_code_too_long")]
    public void BadPayloads_AreRefused(string payload, string? format, string code)
    {
        var error = Assert.Throws<FieldRuleViolationException>(() => CadPayloadParser.Parse(payload, format));

        Assert.Equal(code, error.Code);
    }

    [Fact]
    public void TooManyParts_AreRefused()
    {
        var payload = "code\n" + string.Join('\n', Enumerable.Range(0, CadPartRules.MaxParts + 1).Select(i => i.ToString(CultureInfo.InvariantCulture)));

        Assert.Throws<FieldRuleViolationException>(() => CadPayloadParser.Parse(payload, "csv"));
    }

    [Fact]
    public void Documents_AreMatchedByCodeAndChecksum()
    {
        static ComparedDocumentDto Document(string code, string checksum) => new(code, code, "drawing", "approved", 1, code, checksum);

        var comparison = DocumentComparison.Compare(
            Guid.NewGuid(),
            Guid.NewGuid(),
            [Document("same", "1"), Document("changed", "2"), Document("removed", "3")],
            [Document("same", "1"), Document("changed", "4"), Document("added", "5")]);

        Assert.Equal("added", Assert.Single(comparison.Added).Code);
        Assert.Equal("removed", Assert.Single(comparison.Removed).Code);
        Assert.Equal("changed", Assert.Single(comparison.Changed).Code);
        Assert.Equal("same", Assert.Single(comparison.Unchanged).Code);
    }

    [Fact]
    public void Trail_AppendsEvents()
    {
        var document = new TechnicalDocument();
        DocumentTrail.Append(document, "created", Guid.NewGuid(), DateTime.UtcNow);
        DocumentTrail.Append(document, "version_added", userId: null, DateTime.UtcNow, "note", new TechnicalDocumentVersion { Version = 1, ChecksumSha256 = "abc" });

        Assert.Contains("\"checksum\":\"abc\"", document.AuditTrailJson, StringComparison.Ordinal);
        Assert.Contains("\"event\":\"created\"", document.AuditTrailJson, StringComparison.Ordinal);
    }
}
