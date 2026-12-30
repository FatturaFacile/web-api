// <copyright file="CommunicationRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Communication;

/// <summary>The shared values of the communication routes.</summary>
public static class CommunicationRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/communication";

    /// <summary>The module of those who write to customers.</summary>
    public const string Module = "communication";

    /// <summary>The module of the channel settings: owners and administrators.</summary>
    public const string ChannelsModule = "integrations";
}
