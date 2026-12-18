// <copyright file="DeleteRateCardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Removes a rate card; hours already logged keep the rates they were costed with.</summary>
/// <param name="Id">The rate card.</param>
public sealed record DeleteRateCardCommand(Guid Id) : ICommand<Unit>;
