// <copyright file="ListUsTaxExemptionCertificatesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListUsTaxExemptionCertificatesQueryHandlerTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Handle_ListsByStateThenIssueDay()
    {
        _harness.GrantAccounting();
        var contact = Guid.NewGuid();
        _ = _harness.AddCertificate(contact, "TX", "2024-01-01");
        _ = _harness.AddCertificate(contact, "CA", "2026-01-01");
        _ = _harness.AddCertificate(contact, "CA", "2025-01-01");

        var rows = await Handler().Handle(new ListUsTaxExemptionCertificatesQuery(), CancellationToken.None);

        Assert.Equal([("CA", "2025-01-01"), ("CA", "2026-01-01"), ("TX", "2024-01-01")], rows.Select(r => (r.State, r.IssuedOn)));
    }

    [Fact]
    public async Task Handle_FiltersByTheContactAndTheStateIgnoringTheCase()
    {
        _harness.GrantAccounting();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        _ = _harness.AddCertificate(first, "CA");
        _ = _harness.AddCertificate(first, "TX");
        _ = _harness.AddCertificate(second, "CA");

        var byContact = await Handler().Handle(new ListUsTaxExemptionCertificatesQuery(ContactId: first), CancellationToken.None);
        var byState = await Handler().Handle(new ListUsTaxExemptionCertificatesQuery(State: " ca "), CancellationToken.None);
        var both = await Handler().Handle(new ListUsTaxExemptionCertificatesQuery(first, "tx"), CancellationToken.None);
        var blank = await Handler().Handle(new ListUsTaxExemptionCertificatesQuery(State: " "), CancellationToken.None);

        Assert.Equal(2, byContact.Count);
        Assert.Equal(2, byState.Count);
        Assert.Equal("TX", Assert.Single(both).State);
        Assert.Equal(3, blank.Count);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListUsTaxExemptionCertificatesQuery(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListUsTaxExemptionCertificatesQueryHandler Handler() => new(_harness.Access, _harness.Certificates);
}
