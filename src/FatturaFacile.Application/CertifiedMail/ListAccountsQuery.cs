// <copyright file="ListAccountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The mailboxes of the company, by name.
/// </summary>
public sealed record ListAccountsQuery : IRequest<IReadOnlyList<AccountDto>>;
