// <copyright file="CustomsTradeComplianceHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Customs;
using FatturaFacile.Application.Customs.TradeCompliance;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Customs;

/// <summary>What the archived assessment decisions change on the proof of export and the dashboard.</summary>
public sealed class CustomsTradeComplianceHandlersTests
{
    private readonly CustomsDeclaration _export = new() { DeclarationType = CustomsDeclarationTypes.Export, Status = CustomsDeclarationStatuses.Accepted };
    private readonly Mock<IRepository<CustomsDeclaration>> _declarations = new();
    private readonly Mock<ICustomsAssessmentReader> _assessments = new();

    /// <summary>Initializes a new instance of the <see cref="CustomsTradeComplianceHandlersTests"/> class.</summary>
    public CustomsTradeComplianceHandlersTests()
    {
        _ = _declarations.Setup(r => r.GetByIdAsync(_export.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_export);
        _ = _declarations.Setup(r => r.ListAsync(It.IsAny<Expression<Func<CustomsDeclaration, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([_export]);
        _ = _assessments.Setup(a => a.ListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(
        [
            new CustomsAssessmentSummaryDto(Guid.NewGuid(), _export.Id, ICustomsAssessmentReader.ExportDocumentType, 1),
            new CustomsAssessmentSummaryDto(Guid.NewGuid(), _export.Id, ICustomsAssessmentReader.ExportDocumentType, 2),
        ]);
    }

    /// <summary>The latest export decision is the proof.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ExportProof_IsTheLatestDecision()
    {
        var store = new CustomsDeclarationStore(_declarations.Object, Mock.Of<IRepository<CustomsDeclarationItem>>(), Mock.Of<IMapper>());
        var handler = new GetCustomsExportProofQueryHandler(store, _assessments.Object);

        var proof = await handler.Handle(new GetCustomsExportProofQuery(_export.Id), CancellationToken.None);

        Assert.True(proof.HasProof);
        Assert.Equal(2, proof.Decision?.Version);
    }

    /// <summary>A proven export is archived and no longer missing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dashboard_ArchivesAProvenExport()
    {
        var links = new CustomsInvoiceLinks(Mock.Of<IRepository<CustomsDeclarationInvoice>>(), Mock.Of<IRepository<Invoice>>());
        var handler = new GetCustomsTradeDashboardQueryHandler(_declarations.Object, _assessments.Object, links, Mock.Of<IDateTimeProvider>());

        var dashboard = await handler.Handle(new GetCustomsTradeDashboardQuery(), CancellationToken.None);

        Assert.Equal(1, dashboard.ByStage[CustomsWorkflowStages.ArchivedEvv]);
        Assert.Empty(dashboard.MissingEvv);
        Assert.Equal(0, dashboard.TransitOverdue);
    }
}
