// <copyright file="ListChannelsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Lists the configured channels.</summary>
public sealed record ListChannelsQuery : IRequest<IReadOnlyList<CommunicationChannelDto>>;
