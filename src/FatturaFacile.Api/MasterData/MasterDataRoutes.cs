// <copyright file="MasterDataRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.MasterData;

/// <summary>The routes and module of master data management.</summary>
public static class MasterDataRoutes
{
    /// <summary>The root route.</summary>
    public const string Root = "api/v{version:apiVersion}/mdm";

    /// <summary>The module.</summary>
    public const string Module = "mdm";

    /// <summary>The prefix of the message keys.</summary>
    public const string Messages = "mdm.message.";
}
