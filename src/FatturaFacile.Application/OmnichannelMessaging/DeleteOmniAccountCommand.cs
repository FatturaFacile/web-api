// <copyright file="DeleteOmniAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Removes an account; its templates stay.</summary>
/// <param name="Id">The account.</param>
public sealed record DeleteOmniAccountCommand(Guid Id) : IRequest<bool>;
