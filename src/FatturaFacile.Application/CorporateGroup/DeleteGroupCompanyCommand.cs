// <copyright file="DeleteGroupCompanyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Deletes a company (soft delete).</summary>
/// <param name="Id">The company.</param>
public sealed record DeleteGroupCompanyCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
