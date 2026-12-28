// <copyright file="GetOmniMediaQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The PDF of a message, asked for with a temporary token and no user session.</summary>
/// <param name="MessageId">The message.</param>
/// <param name="Token">The token of the address.</param>
public sealed record GetOmniMediaQuery(Guid MessageId, string? Token) : IRequest<OmniMediaFile?>
{
    /// <summary>Keeps the token out of logs.</summary>
    /// <returns>The type name.</returns>
    public override string ToString() => nameof(GetOmniMediaQuery);
}
