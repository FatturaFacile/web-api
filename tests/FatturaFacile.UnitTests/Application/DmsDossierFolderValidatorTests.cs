// <copyright file="DmsDossierFolderValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the folder, dossier, extraction and restore requests of the document manager.</summary>
public sealed class DmsDossierFolderValidatorTests
{
    private static readonly byte[] Pdf = [.. "%PDF-1.4 test"u8];

    /// <summary>A new folder needs a name of at most 190 characters, valid roles and a real parent id.</summary>
    [Fact]
    public void NewFolders_CheckTheNameTheRolesAndTheParent()
    {
        var validator = new CreateFolderCommandValidator();

        Assert.True(validator.Validate(new CreateFolderCommand("Contracts", Guid.NewGuid(), ["admin", "accountant"])).IsValid);
        Assert.True(validator.Validate(new CreateFolderCommand("Contracts", null, null)).IsValid);
        Assert.Equal("name", Assert.Single(validator.Validate(new CreateFolderCommand(null, null, null)).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(new CreateFolderCommand(" ", null, null)).Errors).PropertyName);
        Assert.Equal("name", Assert.Single(validator.Validate(new CreateFolderCommand(new string('n', 191), null, null)).Errors).PropertyName);
        Assert.Equal("parent_id", Assert.Single(validator.Validate(new CreateFolderCommand("A", Guid.Empty, null)).Errors).PropertyName);
        Assert.Equal("access_roles.1", Assert.Single(validator.Validate(new CreateFolderCommand("A", null, ["admin", " "])).Errors).PropertyName);
        Assert.Equal("access_roles.0", Assert.Single(validator.Validate(new CreateFolderCommand("A", null, [new string('r', 61)])).Errors).PropertyName);
    }

    /// <summary>Changing a folder checks only what is sent besides the name.</summary>
    [Fact]
    public void ChangedFolders_CheckOnlyWhatIsSent()
    {
        var validator = new UpdateFolderCommandValidator();
        var id = Guid.NewGuid();
        var none = default(Optional<Guid?>);
        var noRoles = default(Optional<IReadOnlyList<string>?>);

        Assert.True(validator.Validate(new UpdateFolderCommand(id, "New", none, noRoles)).IsValid);
        Assert.True(validator.Validate(new UpdateFolderCommand(id, "New", new Optional<Guid?>(null), new Optional<IReadOnlyList<string>?>(null))).IsValid);
        Assert.True(validator.Validate(new UpdateFolderCommand(id, "New", new Optional<Guid?>(Guid.NewGuid()), new Optional<IReadOnlyList<string>?>(["admin"]))).IsValid);
        Assert.Equal("name", Assert.Single(validator.Validate(new UpdateFolderCommand(id, null, none, noRoles)).Errors).PropertyName);
        Assert.Equal("parent_id", Assert.Single(validator.Validate(new UpdateFolderCommand(id, "New", new Optional<Guid?>(Guid.Empty), noRoles)).Errors).PropertyName);
        Assert.Equal("access_roles.0", Assert.Single(validator.Validate(new UpdateFolderCommand(id, "New", none, new Optional<IReadOnlyList<string>?>([" "]))).Errors).PropertyName);
    }

    /// <summary>The fields of a confirmation are required and limited in the size of names and values.</summary>
    [Fact]
    public void Confirmations_NeedFields()
    {
        var validator = new ConfirmExtractionCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new ConfirmExtractionCommand(id, new Dictionary<string, string?> { ["total_amount"] = "10.00", ["currency"] = null })).IsValid);
        Assert.True(validator.Validate(new ConfirmExtractionCommand(id, new Dictionary<string, string?>())).IsValid);
        Assert.Equal("fields", Assert.Single(validator.Validate(new ConfirmExtractionCommand(id, null)).Errors).PropertyName);
        Assert.Equal("fields", Assert.Single(validator.Validate(new ConfirmExtractionCommand(id, new Dictionary<string, string?> { [" "] = "x" })).Errors).PropertyName);
        Assert.Equal("fields", Assert.Single(validator.Validate(new ConfirmExtractionCommand(id, new Dictionary<string, string?> { [new string('k', 101)] = "x" })).Errors).PropertyName);
        Assert.Equal("fields.total", Assert.Single(validator.Validate(new ConfirmExtractionCommand(id, new Dictionary<string, string?> { ["total"] = new string('v', 256) })).Errors).PropertyName);
    }

    /// <summary>The comment of a restore is limited.</summary>
    [Fact]
    public void Restores_LimitTheComment()
    {
        var validator = new RestoreDocumentVersionCommandValidator();

        Assert.True(validator.Validate(new RestoreDocumentVersionCommand(Guid.NewGuid(), Guid.NewGuid(), null)).IsValid);
        Assert.True(validator.Validate(new RestoreDocumentVersionCommand(Guid.NewGuid(), Guid.NewGuid(), new string('c', 500))).IsValid);
        Assert.Equal("comment", Assert.Single(validator.Validate(new RestoreDocumentVersionCommand(Guid.NewGuid(), Guid.NewGuid(), new string('c', 501))).Errors).PropertyName);
    }

    /// <summary>A dossier upload needs one to twenty files of an accepted type and size, and limited texts.</summary>
    [Fact]
    public void DossierUploads_CheckTheFilesAndTheTexts()
    {
        var validator = new UploadDossierDocumentsCommandValidator();
        var good = new DmsUpload("a.pdf", Pdf);
        var many = Enumerable.Repeat(good, UploadDossierDocumentsCommandValidator.MaxFiles).ToList();
        var tooMany = Enumerable.Repeat(good, UploadDossierDocumentsCommandValidator.MaxFiles + 1).ToList();

        Assert.True(validator.Validate(Upload([good])).IsValid);
        Assert.True(validator.Validate(Upload(many)).IsValid);
        Assert.Equal("files", Assert.Single(validator.Validate(Upload(null)).Errors).PropertyName);
        Assert.Equal("files", Assert.Single(validator.Validate(Upload([])).Errors).PropertyName);
        Assert.Equal("files", Assert.Single(validator.Validate(Upload(tooMany)).Errors).PropertyName);
        Assert.Equal("files.1", Assert.Single(validator.Validate(Upload([good, new DmsUpload("a.exe", Pdf)])).Errors).PropertyName);
        Assert.Equal("files.0", Assert.Single(validator.Validate(Upload([new DmsUpload("a.pdf", new byte[(DmsFileRules.MaxKilobytes * 1024) + 1])])).Errors).PropertyName);
        Assert.Equal("document_type", Assert.Single(validator.Validate(Upload([good]) with { DocumentType = new string('t', 101) }).Errors).PropertyName);
        Assert.Equal("comment", Assert.Single(validator.Validate(Upload([good]) with { Comment = new string('c', 501) }).Errors).PropertyName);
        Assert.Equal("folder_id", Assert.Single(validator.Validate(Upload([good]) with { FolderId = Guid.Empty }).Errors).PropertyName);
    }

    /// <summary>The filters of the dossier list accept the known sources and flags and an ordered period.</summary>
    [Fact]
    public void DossierLists_CheckTheFilters()
    {
        var validator = new ListDossierDocumentsQueryValidator();

        Assert.True(validator.Validate(Query()).IsValid);
        Assert.True(validator.Validate(Query() with { Source = "capture", Confidential = "TRUE", Q = "x", DocumentType = "invoice", FolderId = Guid.NewGuid() }).IsValid);
        Assert.True(validator.Validate(Query() with { DateFrom = new DateOnly(2026, 1, 1), DateTo = new DateOnly(2026, 1, 1) }).IsValid);
        Assert.Equal("source", Assert.Single(validator.Validate(Query() with { Source = "bogus" }).Errors).PropertyName);
        Assert.Equal("confidential", Assert.Single(validator.Validate(Query() with { Confidential = "maybe" }).Errors).PropertyName);
        Assert.Equal("folder_id", Assert.Single(validator.Validate(Query() with { FolderId = Guid.Empty }).Errors).PropertyName);
        Assert.Equal("q", Assert.Single(validator.Validate(Query() with { Q = new string('q', 201) }).Errors).PropertyName);
        Assert.Equal("document_type", Assert.Single(validator.Validate(Query() with { DocumentType = new string('t', 101) }).Errors).PropertyName);
        Assert.Equal("date_to", Assert.Single(validator.Validate(Query() with { DateFrom = new DateOnly(2026, 2, 1), DateTo = new DateOnly(2026, 1, 1) }).Errors).PropertyName);
    }

    private static UploadDossierDocumentsCommand Upload(IReadOnlyList<DmsUpload>? files) =>
        new("contact", Guid.NewGuid(), files, DocumentType: null, FolderId: null, IsConfidential: null, Comment: null, AllowDuplicate: null);

    private static ListDossierDocumentsQuery Query() =>
        new("contact", Guid.NewGuid(), GridRequest.Default, Q: null, FolderId: null, DocumentType: null, Source: null, Confidential: null, DateFrom: null, DateTo: null);
}
