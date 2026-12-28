// <copyright file="AssociationCatalogValueTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Catalogs;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Tests of the random identifiers of secret ballots and of the catalog names.</summary>
public sealed class AssociationCatalogValueTests
{
    /// <summary>Vote and voter rows have random identifiers, which do not reveal their order.</summary>
    [Fact]
    public void SecretBallotRows_HaveRandomIdentifiers()
    {
        Assert.Equal(4, new AssociationBallotVote().Id.Version);
        Assert.Equal(4, new AssociationBallotVoter().Id.Version);
    }

    /// <summary>A flag accepts booleans and the digits zero and one only.</summary>
    /// <param name="json">The payload value.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("true", true)]
    [InlineData("\"1\"", true)]
    [InlineData("0", true)]
    [InlineData("\"yes\"", false)]
    [InlineData("[]", false)]
    public void Flag_IsStrict(string json, bool valid)
    {
        var field = new CatalogField<AssociationRegistryType>
        {
            Name = "active",
            Kind = CatalogFieldKind.Flag,
            Read = _ => null,
            Write = (_, _) => { },
            Selector = (AssociationRegistryType t) => t.Name,
            Column = _ => { },
        };
        using var document = JsonDocument.Parse(json);

        var error = CatalogValueReader.Read(field, document.RootElement, out var value);

        Assert.Equal(valid, error is null);
        Assert.Equal(valid, value is bool);
    }
}
