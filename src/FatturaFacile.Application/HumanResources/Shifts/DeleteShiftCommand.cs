// <copyright file="DeleteShiftCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Removes a shift from the plan (soft delete).</summary>
/// <param name="Id">The shift.</param>
public sealed record DeleteShiftCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
