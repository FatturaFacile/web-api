// <copyright file="ListAvailableWidgetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Lists the widgets a user can put on the dashboard.
/// </summary>
public sealed record ListAvailableWidgetsQuery : IQuery<IReadOnlyList<WidgetDescriptorDto>>;
