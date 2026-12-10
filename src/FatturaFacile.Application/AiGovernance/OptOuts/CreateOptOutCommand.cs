// <copyright file="CreateOptOutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Registers the objection of a user, customer, supplier or employee, effective immediately (Laravel "OptOutController@store").
/// </summary>
/// <param name="SubjectType">The kind of the subject: user, customer, supplier or employee.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="Reason">Why the subject objects.</param>
public sealed record CreateOptOutCommand(string? SubjectType, Guid? SubjectId, string? Reason) : ICommand<OptOutDto>, ITransactionalRequest;
