// <copyright file="DeleteOfficeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>Deletes an enforcement office.</summary>
/// <param name="Id">The office.</param>
public sealed record DeleteOfficeCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
