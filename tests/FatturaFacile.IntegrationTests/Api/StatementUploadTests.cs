// <copyright file="StatementUploadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Api.Banking;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class StatementUploadTests
{
    [Fact]
    public async Task Read_ReturnsTheTextOfTheFileWithoutTheByteOrderMark()
    {
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes("<a>text</a>")).ToArray();
        await using var stream = new MemoryStream(bytes);
        var file = new FormFile(stream, 0, bytes.Length, "file", "a.xml");

        var text = await StatementUpload.ReadAsync(file, CancellationToken.None);

        Assert.Equal("<a>text</a>", text);
    }

    [Fact]
    public async Task Read_RejectsNull() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => StatementUpload.ReadAsync(null!, CancellationToken.None));

    [Fact]
    public void ReadAutoReconcile_PrefersTheFormFieldThenTheQueryString()
    {
        var form = new DefaultHttpContext();
        form.Request.ContentType = "application/x-www-form-urlencoded";
        form.Request.Form = new FormCollection(new Dictionary<string, StringValues> { ["auto_reconcile"] = "false" });
        form.Request.QueryString = new QueryString("?auto_reconcile=true");
        var query = new DefaultHttpContext();
        query.Request.QueryString = new QueryString("?auto_reconcile=0");

        Assert.Equal("false", StatementUpload.ReadAutoReconcile(form.Request));
        Assert.Equal("0", StatementUpload.ReadAutoReconcile(query.Request));
    }

    [Fact]
    public void ReadAutoReconcile_IsNullWhenNothingIsSentAndRejectsNull()
    {
        var context = new DefaultHttpContext();
        context.Request.ContentType = "application/x-www-form-urlencoded";
        context.Request.Form = new FormCollection([]);

        Assert.Null(StatementUpload.ReadAutoReconcile(context.Request));
        _ = Assert.Throws<ArgumentNullException>(() => StatementUpload.ReadAutoReconcile(null!));
    }
}
