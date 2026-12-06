// <copyright file="IQuery{TResponse}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Messaging;

/// <summary>
/// A CQRS query: a side-effect-free read.
/// </summary>
/// <typeparam name="TResponse">The result type.</typeparam>
public interface IQuery<out TResponse> : IRequest<TResponse>;
