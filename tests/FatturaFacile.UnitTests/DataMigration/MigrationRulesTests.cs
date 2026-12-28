// <copyright file="MigrationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DataMigration;

namespace FatturaFacile.UnitTests.DataMigration;

/// <summary>Column detection and row checks.</summary>
public sealed class MigrationRulesTests
{
    /// <summary>Templates win over names, names over aliases, aliases over sample values.</summary>
    [Fact]
    public void Detect_RanksTheSources()
    {
        var samples = new List<IReadOnlyDictionary<string, string>> { new Dictionary<string, string>(StringComparer.Ordinal) { ["Kontakt"] = "a@b.ch" } };
        var template = new Dictionary<string, MigrationColumnMapping>(StringComparer.Ordinal) { ["phone"] = new() { SourceColumn = "Nummer", DefaultValue = "0" } };

        var mapping = MigrationColumnDetector.Detect(MigrationEntities.Customers, ["Ragione Sociale", "country", "Kontakt", "Nummer"], samples, template);

        Assert.Equal(("Ragione Sociale", 0.92m), (mapping["company_name"].SourceColumn, mapping["company_name"].Confidence));
        Assert.Equal(("country", 0.98m), (mapping["country"].SourceColumn, mapping["country"].Confidence));
        Assert.Equal(("Kontakt", 0.78m), (mapping["email"].SourceColumn, mapping["email"].Confidence));
        Assert.Equal(("Nummer", "0"), (mapping["phone"].SourceColumn, mapping["phone"].DefaultValue));
        Assert.Null(mapping["sdi_code"].SourceColumn);
    }

    /// <summary>The formats are recognised in the sample values.</summary>
    [Fact]
    public void Refine_ReadsTheSamples()
    {
        var transformations = new MigrationTransformations();

        MigrationColumnDetector.Refine(transformations, [new Dictionary<string, string>(StringComparer.Ordinal) { ["d"] = "01.03.2025", ["a"] = "1'000.00" }]);

        Assert.Equal(("d.m.Y", "'", "."), (transformations.DateFormat, transformations.ThousandSeparator, transformations.DecimalSeparator));
    }

    /// <summary>Every rejected value has its own code.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="code">The code.</param>
    [Theory]
    [InlineData("Customers", "company_name", "", "MISSING_REQUIRED_FIELD")]
    [InlineData("Customers", "vat_number", "123", "INVALID_ITALIAN_VAT")]
    [InlineData("Customers", "fiscal_code", "XX", "INVALID_ITALIAN_FISCAL_CODE")]
    [InlineData("Customers", "uid_number", "CHE-000.000.001", "INVALID_SWISS_UID")]
    [InlineData("Customers", "iban", "CH0000000000000000000", "INVALID_IBAN_CHECKSUM")]
    [InlineData("Customers", "qr_iban", "CH9300762011623852957", "INVALID_SWISS_QR_IBAN")]
    [InlineData("Customers", "email", "nobody", "INVALID_VALUE")]
    [InlineData("Customers", "country", "ITA", "INVALID_VALUE")]
    [InlineData("Customers", "payment_terms_days", "1.5", "INVALID_NUMBER")]
    [InlineData("Products", "sale_price", "-1", "INVALID_NUMBER")]
    [InlineData("Products", "tax_rate", "101", "INVALID_NUMBER")]
    [InlineData("Employees", "hire_date", "soon", "INVALID_DATE")]
    [InlineData("Employees", "currency", "XXX", "UNKNOWN_CURRENCY_CODE")]
    [InlineData("Products", "unit_measure", "abcdefghijklmnopqrstuvwxyz", "VALUE_TOO_LONG")]
    [InlineData("OpenArApItems", "open_amount", "2000", "OPEN_AMOUNT_EXCEEDS_ORIGINAL")]
    [InlineData("HistoricalInvoices", "total_gross", "1", "INVOICE_TOTAL_MISMATCH")]
    [InlineData("OpeningGlBalances", "credit_amount", "5", "INVALID_VALUE")]
    public void Check_ReportsTheCode(string entity, string field, string value, string code)
    {
        var raw = MigrationSchema.Of(entity).ToDictionary(f => f.Field, f => f.Sample, StringComparer.Ordinal);
        raw["country"] = "IT";
        raw[field] = value;

        var result = MigrationRowChecker.Check(entity, raw, new Dictionary<string, MigrationColumnMapping>(StringComparer.Ordinal), new MigrationTransformations());

        Assert.Contains(result.Issues, i => string.Equals(i.Code, code, StringComparison.Ordinal));
    }

    /// <summary>The template row of every entity passes.</summary>
    [Fact]
    public void Check_AcceptsTheSamples()
    {
        foreach (var entity in MigrationEntities.All)
        {
            var raw = MigrationSchema.Of(entity).ToDictionary(f => f.Field, f => f.Sample, StringComparer.Ordinal);

            var result = MigrationRowChecker.Check(entity, raw, new Dictionary<string, MigrationColumnMapping>(StringComparer.Ordinal), new MigrationTransformations());

            Assert.Empty(result.Issues);
        }
    }
}
