// <copyright file="ListOmniThreadMessagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The timeline of a conversation, oldest message first.</summary>
/// <param name="ThreadId">The conversation.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListOmniThreadMessagesQuery(Guid ThreadId, GridRequest Grid) : IRequest<GridResult<OmniMessageDto>>;
