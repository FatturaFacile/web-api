// <copyright file="DeleteCoProductRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Deletes an allocation rule.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteCoProductRuleCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
