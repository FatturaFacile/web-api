// <copyright file="PollSdiChannelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Reads the channel of the current tenant now. Owners and administrators only.
/// </summary>
public sealed record PollSdiChannelCommand : ICommand<Unit>, ITransactionalRequest;
