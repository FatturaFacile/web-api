// <copyright file="CreateShiftTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Creates a working, absence or on-call shift type.</summary>
public sealed record CreateShiftTypeCommand : ShiftTypeFields, ICommand<ShiftTypeDto>, ITransactionalRequest;
