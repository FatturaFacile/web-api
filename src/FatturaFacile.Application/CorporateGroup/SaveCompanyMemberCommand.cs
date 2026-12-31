// <copyright file="SaveCompanyMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Gives a user of the tenant access to a company, or changes it.</summary>
public sealed record SaveCompanyMemberCommand : ICommand<CompanyMemberDto>, ITransactionalRequest
{
    /// <summary>Gets the company.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the role.</summary>
    public string? Role { get; init; }

    /// <summary>Gets the extra permissions.</summary>
    public IReadOnlyList<string>? Permissions { get; init; }
}
