// <copyright file="CrmSalesRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Crm.Activities;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Crm.Pipelines;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Crm;

/// <summary>The rules of the sales core that need no database.</summary>
public sealed class CrmSalesRulesTests
{
    [Fact]
    public void Body_TrimsTextsAndKeepsAbsentFieldsApartFromNulls()
    {
        using var document = JsonDocument.Parse("""{"company_name":"  Acme  ","title":null}""");

        var command = CrmBody.Read<SaveCrmLeadCommand>(document.RootElement);

        Assert.Equal("Acme", command.CompanyName.Value);
        Assert.True(command.Title.HasValue);
        Assert.Null(command.Title.Value);
        Assert.False(command.Email.HasValue);
    }

    [Fact]
    public void Body_RejectsAValueOfTheWrongType()
    {
        using var document = JsonDocument.Parse("""{"company_size":"many"}""");

        _ = Assert.Throws<FieldRuleViolationException>(() => CrmBody.Read<SaveCrmLeadCommand>(document.RootElement));
    }

    [Theory]
    [InlineData(1000, 25, 250)]
    [InlineData(999.99, 50, 500)]
    public void Weighted_RoundsToCents(double amount, double probability, double expected) =>
        Assert.Equal((decimal)expected, CrmText.Weighted((decimal)amount, (decimal)probability));

    [Fact]
    public void Catalog_CoversTheFiveLocalesAndTheClosingStages()
    {
        Assert.All(
            CrmSalesCatalog.Stages,
            stage => Assert.Equal(5, CrmText.Map(stage.Translations)!.Count));
        Assert.Single(CrmSalesCatalog.Stages, stage => stage.IsWon);
        Assert.Single(CrmSalesCatalog.Stages, stage => stage.IsLost);
        Assert.Equal(2, CrmSalesCatalog.Pipelines.Count);
    }

    [Theory]
    [InlineData("call", true)]
    [InlineData("nope", false)]
    public void Activity_AcceptsOnlyKnownTypes(string type, bool valid)
    {
        var result = new CreateCrmActivityCommandValidator().Validate(new CreateCrmActivityCommand { Subject = "x", Type = type });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void Activity_RequiresBothPartsOfTheRelatedRecord()
    {
        var result = new CreateCrmActivityCommandValidator().Validate(
            new CreateCrmActivityCommand { Subject = "x", Type = CrmActivityTypes.Call, RelatedType = CrmRelatedTypes.Lead });

        Assert.False(result.IsValid);
    }
}
