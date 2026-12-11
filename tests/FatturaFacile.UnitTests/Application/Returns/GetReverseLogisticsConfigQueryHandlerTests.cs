// <copyright file="GetReverseLogisticsConfigQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.Settings;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class GetReverseLogisticsConfigQueryHandlerTests
{
    [Fact]
    public async Task Handle_UsesTheStoredTextsWhenNothingIsTranslated()
    {
        var translator = new Mock<ITranslator>();
        _ = translator.Setup(t => t.TranslateAsync(It.IsAny<string>(), null, null, It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
        var handler = Build(translator, new ReturnReasonCode("custom", "Custom reason"));

        var config = await handler.Handle(new GetReverseLogisticsConfigQuery(), CancellationToken.None);

        Assert.Equal([new ReverseLogisticsReasonDto("custom", "Custom reason", false)], config.ReasonCodes);
        Assert.Equal(["grade_a", "grade_b", "grade_c", "scrap_or_supplier"], config.Grades.Select(g => g.Code));
        Assert.Equal([0m, 20m, 35m, 100m], config.Grades.Select(g => g.DefaultDevaluationPercent));
        Assert.Equal(("Grade A", string.Empty), (config.Grades[0].Label, config.TaxRules.ItArt26Summary));
        Assert.Equal((30, 730, 10m, 15), (config.Settings.ReturnWindowDays, config.Settings.WarrantyWindowDays, config.Settings.DefaultRestockingFeePercent, config.Settings.AdvanceReplacementSlaDays));
    }

    [Fact]
    public async Task Handle_UsesTheTranslatedTextsAndIgnoresAKeyEcho()
    {
        var translator = new Mock<ITranslator>();
        _ = translator.Setup(t => t.TranslateAsync("returns_rl.reasons.custom", null, null, It.IsAny<CancellationToken>())).ReturnsAsync("returns_rl.reasons.custom");
        _ = translator.Setup(t => t.TranslateAsync("returns_rl.grades.grade_a", null, null, It.IsAny<CancellationToken>())).ReturnsAsync("Grado A");
        var handler = Build(translator, new ReturnReasonCode("custom", "Custom reason"));

        var config = await handler.Handle(new GetReverseLogisticsConfigQuery(), CancellationToken.None);

        Assert.Equal("Custom reason", config.ReasonCodes[0].Label);
        Assert.Equal("Grado A", config.Grades[0].Label);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static GetReverseLogisticsConfigQueryHandler Build(Mock<ITranslator> translator, ReturnReasonCode reason)
    {
        var setting = new ReturnsSetting();
        setting.MarkReasonCodesSeeded();
        var settings = new Mock<IRepository<ReturnsSetting>>();
        _ = settings.Setup(s => s.ListAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync([setting]);
        _ = settings.Setup(s => s.GetByIdAsync(setting.Id, It.IsAny<CancellationToken>())).ReturnsAsync(setting);
        var reasons = new Mock<IRepository<ReturnReasonCode>>();
        _ = reasons.Setup(r => r.ListAsync(It.IsAny<System.Linq.Expressions.Expression<Func<ReturnReasonCode, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([reason]);
        var provider = new ReturnsSettingsProvider(settings.Object, reasons.Object, new Mock<ITenantProvider>().Object, new Mock<IUnitOfWork>().Object);
        return new GetReverseLogisticsConfigQueryHandler(provider, new ReturnsSettingsReader(provider, reasons.Object), translator.Object);
    }
}
