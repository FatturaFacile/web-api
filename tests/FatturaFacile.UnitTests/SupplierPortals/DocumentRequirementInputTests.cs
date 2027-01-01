// <copyright file="DocumentRequirementInputTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.SupplierPortals;
using Xunit;

namespace FatturaFacile.UnitTests.SupplierPortals;

/// <summary>Tells a field that was left out from one that was sent as null.</summary>
public sealed class DocumentRequirementInputTests
{
    private static readonly JsonSerializerOptions s_options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>A sent null is remembered, a missing field is not.</summary>
    [Fact]
    public void RemembersTheOptionalFieldsThatWereSent()
    {
        var input = JsonSerializer.Deserialize<DocumentRequirementInput>("""{"name":"DURC","country":null,"validity_days":90}""", s_options)!;

        Assert.True(input.HasCountry);
        Assert.Null(input.Country);
        Assert.True(input.HasValidityDays);
        Assert.Equal(90, input.ValidityDays);
        Assert.False(input.HasLegalReference);
        Assert.False(input.HasIssuingAuthority);
        Assert.False(input.HasSupplierCategoryId);
    }
}
