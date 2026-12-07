// <copyright file="ListUs1099RecipientsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListUs1099RecipientsQueryHandlerTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Handle_ListsTheRecipientsByNameIgnoringTheCase()
    {
        _harness.GrantAccounting();
        _ = _harness.AddRecipient("beta");
        _ = _harness.AddRecipient("Zed");
        _ = _harness.AddRecipient("Acme");

        var rows = await Handler().Handle(new ListUs1099RecipientsQuery(), CancellationToken.None);

        Assert.Equal(["Acme", "beta", "Zed"], rows.Select(r => r.Name));
    }

    [Fact]
    public async Task Handle_AnEmptyTenantHasNoRecipients()
    {
        _harness.GrantAccounting();

        var rows = await Handler().Handle(new ListUs1099RecipientsQuery(), CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListUs1099RecipientsQuery(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListUs1099RecipientsQueryHandler Handler() => new(_harness.Access, _harness.Recipients);
}
