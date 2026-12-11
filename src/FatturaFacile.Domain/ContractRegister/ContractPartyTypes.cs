// <copyright file="ContractPartyTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// What a party of a contract points at (Laravel "ContractParty::Types"): a contact, a supplier or a user of the company, or an external
/// person by name.
/// </summary>
public static class ContractPartyTypes
{
    /// <summary>A contact of the company.</summary>
    public const string Contact = "contact";

    /// <summary>A supplier of the company.</summary>
    public const string Supplier = "supplier";

    /// <summary>A user that is a member of the company.</summary>
    public const string User = "user";

    /// <summary>A person outside the company, known by name only.</summary>
    public const string External = "external";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Contact, Supplier, User, External];
}
