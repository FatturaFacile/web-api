// <copyright file="DeleteRpLocalHolidayCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Removes a local holiday of the tenant; generic ones cannot be removed.</summary>
/// <param name="Id">The holiday.</param>
public sealed record DeleteRpLocalHolidayCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
