// <copyright file="GetAccessOptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Gets the roles, modules and access levels a platform administrator can assign.
/// </summary>
public sealed record GetAccessOptionsQuery : IQuery<AccessOptionsDto>;
