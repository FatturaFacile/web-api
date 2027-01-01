// <copyright file="DeleteCrmAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Deletes an account; the contact is kept.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteCrmAccountCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
