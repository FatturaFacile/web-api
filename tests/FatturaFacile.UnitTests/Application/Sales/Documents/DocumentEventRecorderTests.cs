// <copyright file="DocumentEventRecorderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Documents;

public sealed class DocumentEventRecorderTests
{
    private readonly InMemoryRepository<DocumentEvent> _events = new();
    private readonly Mock<ICurrentUserService> _user = new();

    [Fact]
    public async Task Record_StoresTheStoredTypeTheUserAndThePayload()
    {
        var user = Guid.NewGuid();
        var document = Guid.NewGuid();
        _user.SetupGet(u => u.UserId).Returns(user);

        await new DocumentEventRecorder(_events, _user.Object).RecordAsync(
            DocumentTypes.Quote,
            document,
            "signed",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["signed_by"] = "Jane" },
            CancellationToken.None);

        var entry = Assert.Single(_events.Added);
        Assert.Equal("App\\Models\\Quote", entry.EventableType);
        Assert.Equal(document, entry.EventableId);
        Assert.Equal("signed", entry.EventName);
        Assert.Equal(user, entry.UserId);
        Assert.Equal(/*lang=json,strict*/ "{\"signed_by\":\"Jane\"}", entry.Payload);
    }

    [Fact]
    public async Task Record_WithoutPayloadOrKnownType_StoresNullAndTheRawType()
    {
        await new DocumentEventRecorder(_events, _user.Object).RecordAsync("work_order", Guid.NewGuid(), "created", payload: null, CancellationToken.None);
        await new DocumentEventRecorder(_events, _user.Object).RecordAsync(DocumentTypes.Quote, Guid.NewGuid(), "created", new Dictionary<string, object?>(StringComparer.Ordinal), CancellationToken.None);

        Assert.Equal("work_order", _events.Added[0].EventableType);
        Assert.Null(_events.Added[0].Payload);
        Assert.Null(_events.Added[0].UserId);
        Assert.Null(_events.Added[1].Payload);
    }

    [Fact]
    public Task Record_BlankType_Throws() =>
        Assert.ThrowsAsync<ArgumentException>(() => new DocumentEventRecorder(_events, _user.Object).RecordAsync(" ", Guid.NewGuid(), "created", payload: null, CancellationToken.None));
}
