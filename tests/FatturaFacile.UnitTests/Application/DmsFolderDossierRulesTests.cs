// <copyright file="DmsFolderDossierRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The folder rules, the dossier types and the errors of the folders, dossiers and extractions.</summary>
public sealed class DmsFolderDossierRulesTests
{
    private static readonly Guid Known = new(9, 8, 7, 6, 5, 4, 3, 2, 1, 0, 1);

    /// <summary>A folder needs a real parent that is not below itself, and a name no sibling has.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FolderRules_CheckTheParentAndTheName()
    {
        var root = new DmsFolder { Name = "Root" };
        var child = new DmsFolder { Name = "Child", ParentId = root.Id };
        var leaf = new DmsFolder { Name = "Leaf", ParentId = child.Id };
        var other = new DmsFolder { Name = "Other" };
        var repository = new Mock<IRepository<DmsFolder>>();
        _ = repository.Setup(r => r.ListAsync(It.IsAny<Expression<Func<DmsFolder, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([root, child, leaf, other]);
        var rules = new DmsFolderRules(repository.Object);

        await rules.EnsureValidAsync(id: null, "New", parentId: null, CancellationToken.None);
        await rules.EnsureValidAsync(id: null, "Child", other.Id, CancellationToken.None);
        await rules.EnsureValidAsync(root.Id, "Root", parentId: null, CancellationToken.None);
        await rules.EnsureValidAsync(leaf.Id, "Leaf", root.Id, CancellationToken.None);
        var missing = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rules.EnsureValidAsync(id: null, "New", Guid.NewGuid(), CancellationToken.None));
        var self = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rules.EnsureValidAsync(root.Id, "Root", root.Id, CancellationToken.None));
        var below = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rules.EnsureValidAsync(root.Id, "Root", leaf.Id, CancellationToken.None));
        var taken = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rules.EnsureValidAsync(id: null, "ROOT", parentId: null, CancellationToken.None));
        var renamed = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rules.EnsureValidAsync(other.Id, "root", parentId: null, CancellationToken.None));
        Assert.Equal("dms_folder_parent_invalid", missing.Code);
        Assert.Equal("dms_folder_parent_invalid", self.Code);
        Assert.Equal("dms_folder_parent_invalid", below.Code);
        Assert.Equal("dms_folder_name_taken", taken.Code);
        Assert.Equal("dms_folder_name_taken", renamed.Code);
    }

    /// <summary>The dossier types are the link types, in alphabetical order, with the key of their name.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DossierTypes_AreTheLinkTypes()
    {
        var handler = new ListDossierTypesQueryHandler(new DmsLinkTargets([new StubTarget("zeta"), new StubTarget("alpha")]));

        var types = await handler.Handle(new ListDossierTypesQuery(), CancellationToken.None);

        Assert.Equal(["alpha", "zeta"], types.Select(t => t.Type));
        Assert.Equal(["dms.dossier_type.alpha", "dms.dossier_type.zeta"], types.Select(t => t.LabelKey));
    }

    /// <summary>The dossier finder names the record, and refuses unknown types and records.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DossierFinder_NamesTheRecord()
    {
        var finder = new DmsDossierFinder(new DmsLinkTargets([new StubTarget("alpha")]), new Mock<IRepository<DmsDocumentLink>>().Object, access: null!);

        Assert.Equal("alpha record", await finder.RequireAsync("alpha", Known, CancellationToken.None));
        var type = await Assert.ThrowsAsync<EntityNotFoundException>(() => finder.RequireAsync("gamma", Known, CancellationToken.None));
        var record = await Assert.ThrowsAsync<EntityNotFoundException>(() => finder.RequireAsync("alpha", Guid.NewGuid(), CancellationToken.None));
        Assert.Equal("dms_dossier_not_found", type.Code);
        Assert.Equal("dms_dossier_not_found", record.Code);
    }

    /// <summary>Every new error carries its code.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("dms_folder_not_found", DmsFolderErrors.NotFound().Code);
        Assert.Equal("dms_folder_name_taken", DmsFolderErrors.NameTaken().Code);
        Assert.Equal("dms_folder_parent_invalid", DmsFolderErrors.ParentInvalid().Code);
        Assert.Equal("dms_folder_not_empty", DmsFolderErrors.NotEmpty().Code);
        Assert.Equal("dms_ocr_job_not_found", DmsDocumentErrors.OcrJobNotFound().Code);
        Assert.Equal("dms_extraction_not_found", DmsDocumentErrors.ExtractionNotFound().Code);
        Assert.Equal("dms_extraction_not_pending", DmsDocumentErrors.ExtractionNotPending().Code);
        Assert.Equal("dms_version_is_current", DmsDocumentErrors.VersionIsCurrent().Code);
        Assert.Equal("created", DmsDossierUploadResultDto.Created);
        Assert.Equal("duplicate", DmsDossierUploadResultDto.Duplicate);
    }

    private sealed class StubTarget(string type) : IDmsLinkTarget
    {
        public string Type => type;

        public Task<string?> FindLabelAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult<string?>(id == Known ? $"{type} record" : null);
    }
}
