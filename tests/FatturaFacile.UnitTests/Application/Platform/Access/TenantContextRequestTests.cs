// <copyright file="TenantContextRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class TenantContextRequestTests
{
    [Fact]
    public void Defaults_ActiveUserOnNonSafeRoute()
    {
        var request = new TenantContextRequest { UserId = Guid.NewGuid(), Method = "GET" };

        Assert.True(request.UserIsActive);
        Assert.False(request.IsReadOnlySafeRoute);
        Assert.Null(request.RequestedTenantId);
    }
}
