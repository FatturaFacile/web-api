// <copyright file="RemoveCompanyMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Removes the access of a user to a company.</summary>
/// <param name="CompanyId">The company.</param>
/// <param name="UserId">The user.</param>
public sealed record RemoveCompanyMemberCommand(Guid CompanyId, Guid UserId) : ICommand<Unit>, ITransactionalRequest;
