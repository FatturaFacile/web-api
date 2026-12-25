// <copyright file="SaveDesignedReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Creates or replaces a designed report.</summary>
/// <param name="Id">The report to replace; <see langword="null"/> to create.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Document">The definition.</param>
/// <param name="Visibility">Who sees it.</param>
/// <param name="SharedRoleIds">The roles.</param>
/// <param name="SharedWith">The users.</param>
/// <param name="IsShared">The older "whole company" flag.</param>
public sealed record SaveDesignedReportCommand(
    Guid? Id,
    string? Name,
    string? Description,
    ReportDocument Document,
    string? Visibility,
    IReadOnlyList<string>? SharedRoleIds,
    IReadOnlyList<string>? SharedWith,
    bool? IsShared)
    : ICommand<DesignedReportDto>, ITransactionalRequest;
