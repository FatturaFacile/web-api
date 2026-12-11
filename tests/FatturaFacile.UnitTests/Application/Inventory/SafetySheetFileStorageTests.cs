// <copyright file="SafetySheetFileStorageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Domain.Exceptions;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class SafetySheetFileStorageTests
{
    private static readonly byte[] Pdf = [.. "%PDF-1.7 body"u8];

    [Theory]
    [InlineData("sheet.pdf", "sheet.pdf")]
    [InlineData("My sheet (v2).pdf", "My_sheet__v2_.pdf")]
    [InlineData("C:\\temp\\evil.pdf", "evil.pdf")]
    [InlineData("../../etc/passwd.pdf", "passwd.pdf")]
    [InlineData("", "safety-data-sheet.pdf")]
    [InlineData(null, "safety-data-sheet.pdf")]
    [InlineData("dir/", "safety-data-sheet.pdf")]
    public void Sanitize_KeepsTheSafeBaseName(string? input, string expected) =>
        Assert.Equal(expected, SafetySheetFileStorage.Sanitize(input));

    [Fact]
    public void Sanitize_CutsALongNameAtTwoHundredCharacters() =>
        Assert.Equal(200, SafetySheetFileStorage.Sanitize(new string('a', 300) + ".pdf").Length);

    [Fact]
    public void DirectoryOf_NamesTheTenantAndTheSheet()
    {
        var tenant = Guid.CreateVersion7();
        var sheet = Guid.CreateVersion7();

        Assert.Equal($"safety-data-sheets/{tenant:D}/{sheet:D}", SafetySheetFileStorage.DirectoryOf(tenant, sheet));
        Assert.Equal($"safety-data-sheets//{sheet:D}", SafetySheetFileStorage.DirectoryOf(null, sheet));
    }

    [Fact]
    public async Task SaveAsync_StoresTheFileUnderTheDirectory_AndLoadAsyncReadsItBack()
    {
        var store = new MemoryStore();
        var storage = new SafetySheetFileStorage(store);

        var stored = await storage.SaveAsync("safety-data-sheets/t/s/", new SafetySheetFile("a b.pdf", "application/pdf", Pdf), CancellationToken.None);
        var loaded = await storage.LoadAsync(stored.Path, "a b.pdf", "application/pdf", CancellationToken.None);

        Assert.Equal(("a_b.pdf", "application/pdf", Pdf.Length), (stored.FileName, stored.MimeType, stored.SizeBytes));
        Assert.StartsWith("safety-data-sheets/t/s/", stored.Path, StringComparison.Ordinal);
        Assert.EndsWith("_a_b.pdf", stored.Path, StringComparison.Ordinal);
        Assert.Equal(Pdf, loaded.Content.ToArray());
        Assert.Equal("a b.pdf", loaded.FileName);
    }

    [Fact]
    public async Task SaveAsync_DefaultsTheMimeTypeToPdf()
    {
        var storage = new SafetySheetFileStorage(new MemoryStore());

        var stored = await storage.SaveAsync("d", new SafetySheetFile("a.pdf", " ", Pdf), CancellationToken.None);

        Assert.Equal(SafetySheetUploadRules.PdfMimeType, stored.MimeType);
    }

    [Fact]
    public async Task LoadAsync_FailsWhenTheFileIsGone()
    {
        var storage = new SafetySheetFileStorage(new MemoryStore());

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => storage.LoadAsync("missing", "a.pdf", "application/pdf", CancellationToken.None));
    }

    [Fact]
    public async Task ArgumentsAreChecked()
    {
        var storage = new SafetySheetFileStorage(new MemoryStore());

        _ = await Assert.ThrowsAnyAsync<ArgumentException>(() => storage.SaveAsync(" ", new SafetySheetFile("a", "b", Pdf), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => storage.SaveAsync("d", null!, CancellationToken.None));
        _ = await Assert.ThrowsAnyAsync<ArgumentException>(() => storage.LoadAsync(" ", "a", "b", CancellationToken.None));
    }

    [Fact]
    public void UploadRules_AcceptAPdf()
    {
        var failures = Check(new SafetySheetFile("sheet.PDF", "application/pdf", Pdf));

        Assert.Empty(failures);
    }

    [Fact]
    public void UploadRules_RequireAFile() =>
        Assert.Equal(["The file field is required."], Check(null));

    [Fact]
    public void UploadRules_RefuseAnotherTypeAndAFakePdf()
    {
        var wrongExtension = Check(new SafetySheetFile("sheet.txt", "text/plain", Pdf));
        var fake = Check(new SafetySheetFile("sheet.pdf", "application/pdf", new byte[] { 1, 2, 3 }));

        Assert.Equal(["The file field must be a file of type: pdf."], wrongExtension);
        Assert.Equal(["The file field must be a file of type: pdf."], fake);
    }

    [Fact]
    public void UploadRules_RefuseAFileOverTwentyMegabytes()
    {
        var content = new byte[(SafetySheetUploadRules.MaxKilobytes * 1024) + 1];
        Pdf.CopyTo(content, 0);

        var failures = Check(new SafetySheetFile("big.pdf", "application/pdf", content));

        Assert.Equal(["The file field must not be greater than 20480 kilobytes."], failures);
    }

    [Fact]
    public void UploadRules_CheckTheirArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => SafetySheetUploadRules.Check<object>(null!, "file", null));
        var context = new ValidationContext<object>(new object());
        _ = Assert.Throws<ArgumentNullException>(() => SafetySheetUploadRules.Check(context, null!, null));
    }

    private static List<string> Check(SafetySheetFile? file) =>
        [.. new FileValidator().Validate(new Holder(file)).Errors.Select(e => e.ErrorMessage)];

    private sealed record Holder(SafetySheetFile? File);

    private sealed class FileValidator : AbstractValidator<Holder>
    {
        public FileValidator()
        {
            _ = RuleFor(h => h.File).Custom((file, context) => SafetySheetUploadRules.Check(context, "file", file));
        }
    }

    private sealed class MemoryStore : ISafetySheetFileStore
    {
        private readonly Dictionary<string, byte[]> _files = [with(StringComparer.Ordinal)];

        public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
        {
            _files[path] = content.ToArray();
            return Task.CompletedTask;
        }

        public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken) =>
            Task.FromResult(_files.TryGetValue(path, out var content) ? content : null);
    }
}
