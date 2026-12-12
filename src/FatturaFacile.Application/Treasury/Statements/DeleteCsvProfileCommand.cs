// <copyright file="DeleteCsvProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Deletes a saved CSV statement profile.
/// </summary>
/// <param name="ProfileId">The profile.</param>
public sealed record DeleteCsvProfileCommand(Guid ProfileId) : ICommand<Unit>, ITransactionalRequest;
