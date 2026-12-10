// <copyright file="UpdateSelfOptOutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// The signed-in user objects to, or accepts again, the AI processing of the own requests (Laravel "OptOutController@updateSelf").
/// </summary>
/// <param name="OptedOut">True to object, false to accept again.</param>
/// <param name="Reason">Why the user objects.</param>
public sealed record UpdateSelfOptOutCommand(bool? OptedOut, string? Reason) : ICommand<OptOutStatusDto>, ITransactionalRequest;
