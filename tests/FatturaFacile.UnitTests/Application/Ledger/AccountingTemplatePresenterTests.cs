// <copyright file="AccountingTemplatePresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccountingTemplatePresenterTests
{
    [Fact]
    public void ToDto_LocalizesTheNameAndTheDescriptionAndKeepsTheStoredJson()
    {
        var harness = new LedgerHarness();
        var template = harness.AddTemplate("CODE", harness.Tenant.Id);

        var dto = AccountingTemplatePresenter.ToDto(template, "it-CH");

        Assert.Equal((template.Id, "CODE", "expense", "standard", "statutory"), (dto.Id, dto.Code, dto.Category, dto.JournalType, dto.LedgerType));
        Assert.Equal(("Nome CODE", "Descrizione CODE"), (dto.Name, dto.Description));
        Assert.Equal(template.NamesJson, dto.Names);
        Assert.Equal(template.DescriptionsJson, dto.Descriptions);
        Assert.Equal(template.ParametersJson, dto.Parameters);
        Assert.Equal(template.LinesJson, dto.Lines);
        Assert.True(dto.IsActive);
        Assert.False(dto.IsSystem);
    }

    [Fact]
    public void ToDto_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => AccountingTemplatePresenter.ToDto(null!, "en"));
}
