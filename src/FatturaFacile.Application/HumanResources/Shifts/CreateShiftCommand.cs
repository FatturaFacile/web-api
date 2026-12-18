// <copyright file="CreateShiftCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Places a draft shift by hand.</summary>
public sealed record CreateShiftCommand : ShiftFields, ICommand<ShiftDto>, ITransactionalRequest;
