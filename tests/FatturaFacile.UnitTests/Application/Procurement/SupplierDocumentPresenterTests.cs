// <copyright file="SupplierDocumentPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierDocumentPresenterTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    [Fact]
    public void Map_CopiesTheDocument()
    {
        var attachment = Guid.NewGuid();
        var document = new SupplierDocument(Guid.NewGuid(), "DURC");
        document.Describe("REF-1", new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1), isMandatory: true, attachment, "Checked");

        var dto = SupplierDocumentPresenter.Map(document, Today);

        Assert.Equal((document.Id, document.SupplierId, "DURC", "REF-1"), (dto.Id, dto.SupplierId, dto.DocumentType, dto.Reference));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1)), (dto.IssuedAt, dto.ExpiresAt));
        Assert.True(dto.IsMandatory);
        Assert.False(dto.IsExpired);
        Assert.Equal(attachment, dto.AttachmentId);
        Assert.Equal("Checked", dto.Notes);
    }

    [Fact]
    public void Map_FlagsADocumentThatExpiredBeforeToday()
    {
        var document = new SupplierDocument(Guid.NewGuid(), "ISO");
        document.Describe(null, null, Today.AddDays(-1), isMandatory: false, null, null);

        Assert.True(SupplierDocumentPresenter.Map(document, Today).IsExpired);
    }

    [Fact]
    public void Map_DoesNotFlagADocumentThatExpiresToday()
    {
        var document = new SupplierDocument(Guid.NewGuid(), "ISO");
        document.Describe(null, null, Today, isMandatory: false, null, null);

        Assert.False(SupplierDocumentPresenter.Map(document, Today).IsExpired);
    }

    [Fact]
    public void Map_DoesNotFlagADocumentWithoutAnExpiry()
    {
        var document = new SupplierDocument(Guid.NewGuid(), "ISO");

        var dto = SupplierDocumentPresenter.Map(document, Today);

        Assert.False(dto.IsExpired);
        Assert.Null(dto.ExpiresAt);
    }

    [Fact]
    public void Map_RejectsAMissingDocument() =>
        Assert.Throws<ArgumentNullException>(() => SupplierDocumentPresenter.Map(null!, Today));
}
