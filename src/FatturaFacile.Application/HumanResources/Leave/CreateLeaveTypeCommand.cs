// <copyright file="CreateLeaveTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Creates a leave type.</summary>
public sealed record CreateLeaveTypeCommand : LeaveTypeFields, ICommand<LeaveTypeDto>, ITransactionalRequest;
