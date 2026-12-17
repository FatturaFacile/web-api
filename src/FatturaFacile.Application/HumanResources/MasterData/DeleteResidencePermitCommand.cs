// <copyright file="DeleteResidencePermitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Removes a permit record.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="PermitId">The permit.</param>
public sealed record DeleteResidencePermitCommand(Guid EmployeeId, Guid PermitId) : ICommand<Unit>, ITransactionalRequest;
