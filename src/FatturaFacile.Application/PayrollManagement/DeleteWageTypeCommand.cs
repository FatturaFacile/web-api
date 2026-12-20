// <copyright file="DeleteWageTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Deletes a wage type that is not part of the standard catalog.</summary>
/// <param name="Id">The wage type.</param>
public sealed record DeleteWageTypeCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
