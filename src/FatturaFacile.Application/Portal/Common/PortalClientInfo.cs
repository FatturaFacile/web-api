// <copyright file="PortalClientInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Client network and user-agent metadata for portal activity logging.
/// </summary>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record PortalClientInfo(string? IpAddress = null, string? UserAgent = null);
