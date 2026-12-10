// <copyright file="GetRecurringContractQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Gets a recurring contract with its lines, its clause and its indexation history.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record GetRecurringContractQuery(Guid Id) : IQuery<RecurringContractDto>;
