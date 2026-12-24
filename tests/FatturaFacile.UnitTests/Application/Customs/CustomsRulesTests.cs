// <copyright file="CustomsRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs;
using FatturaFacile.Application.Customs.Edec;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Customs;

/// <summary>The stages, the totals and the e-dec message of customs.</summary>
public sealed class CustomsRulesTests
{
    /// <summary>The stage follows the status and the assessment decision.</summary>
    /// <param name="status">The status.</param>
    /// <param name="hasDecision">Whether a decision is archived.</param>
    /// <param name="expected">The stage.</param>
    [Theory]
    [InlineData("draft", false, "draft")]
    [InlineData("rejected", false, "draft")]
    [InlineData("submitted", false, "declared")]
    [InlineData("accepted", false, "cleared")]
    [InlineData("accepted", true, "archived_evv")]
    [InlineData("cancelled", false, null)]
    public void Stage_FollowsTheStatus(string status, bool hasDecision, string? expected) =>
        Assert.Equal(expected, CustomsWorkflowStages.Resolve(status, hasDecision));

    /// <summary>The totals are the sum of the lines.</summary>
    [Fact]
    public void Totals_AreTheSumOfTheLines()
    {
        var declaration = new CustomsDeclaration();

        CustomsDeclarationStore.ApplyTotals(
            declaration,
            [
                new CustomsDeclarationItem { GrossMass = 2m, NetMass = 1m, StatisticalValue = 3m, PackageQuantity = 1 },
                new CustomsDeclarationItem { GrossMass = 4m, NetMass = 2m, VatValue = 5m, PackageQuantity = 2 },
            ]);

        Assert.Equal(6m, declaration.TotalGrossMass);
        Assert.Equal(3m, declaration.TotalNetMass);
        Assert.Equal(3m, declaration.TotalStatisticalValue);
        Assert.Equal(5m, declaration.TotalVatValue);
        Assert.Equal(3, declaration.TotalPackages);
    }

    /// <summary>Values are whole francs in the message, and the schema reports what is missing.</summary>
    [Fact]
    public void Message_RoundsFrancsAndIsCheckedAgainstTheSchema()
    {
        var message = EdecDeclarationXmlBuilder.Build(
            new CustomsDeclaration { TraderDeclarationNumber = "T1" },
            [new CustomsDeclarationItem { LineNumber = 1, Description = "Screws", StatisticalValue = 100.5m }],
            new CustomsSettings(),
            consignor: null,
            importer: null,
            consignee: new CustomsParty("Acme", "Via 1", "6900", "Lugano", "CH"));

        Assert.Contains("<statisticalValue>101</statisticalValue>", message, StringComparison.Ordinal);
        Assert.NotEmpty(EdecSchemaValidator.Errors(message));
    }

    /// <summary>Transit has no e-dec message.</summary>
    [Fact]
    public void Message_DoesNotExistForTransit() =>
        Assert.Throws<BusinessRuleViolationException>(() => EdecDeclarationXmlBuilder.Build(
            new CustomsDeclaration { DeclarationType = CustomsDeclarationTypes.Transit },
            [],
            new CustomsSettings(),
            consignor: null,
            importer: null,
            consignee: null));
}
