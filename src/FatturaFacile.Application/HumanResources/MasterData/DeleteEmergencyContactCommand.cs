// <copyright file="DeleteEmergencyContactCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Removes an emergency contact.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="ContactId">The contact.</param>
public sealed record DeleteEmergencyContactCommand(Guid EmployeeId, Guid ContactId) : ICommand<Unit>, ITransactionalRequest;
