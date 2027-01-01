// <copyright file="GetCrmAccountQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Reads an account.</summary>
/// <param name="Id">The id.</param>
public sealed record GetCrmAccountQuery(Guid Id) : IQuery<CrmAccountDto>;
