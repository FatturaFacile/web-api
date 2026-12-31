// <copyright file="GetAccountQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// One mailbox.
/// </summary>
/// <param name="Id">The mailbox.</param>
public sealed record GetAccountQuery(
    Guid Id) : IRequest<AccountDto>;
