// <copyright file="IntercompanyWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Two entities of one owner in a consolidation group, with the contacts that stand for each other.
/// </summary>
/// <param name="Parent">The parent entity.</param>
/// <param name="Member">The member entity.</param>
/// <param name="Group">The consolidation group.</param>
/// <param name="Customer">The contact of the parent that stands for the member.</param>
/// <param name="Supplier">The contact of the member that stands for the parent.</param>
/// <param name="OwnerEmail">The owner of both entities.</param>
/// <param name="ReaderEmail">A read-only user of the parent only.</param>
public sealed record IntercompanyWorld(Guid Parent, Guid Member, string Group, Guid Customer, Guid Supplier, string OwnerEmail, string ReaderEmail);
