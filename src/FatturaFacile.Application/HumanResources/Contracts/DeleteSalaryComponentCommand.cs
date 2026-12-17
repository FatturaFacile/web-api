// <copyright file="DeleteSalaryComponentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Removes a salary component of the active contract.</summary>
/// <param name="Id">The component.</param>
public sealed record DeleteSalaryComponentCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
