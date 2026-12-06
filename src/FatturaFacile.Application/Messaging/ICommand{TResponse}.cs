// <copyright file="ICommand{TResponse}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Messaging;

/// <summary>
/// A CQRS command: an operation that changes state and returns a result.
/// </summary>
/// <typeparam name="TResponse">The result type.</typeparam>
public interface ICommand<out TResponse> : IRequest<TResponse>;
