// <copyright file="ProjectLabel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Common;

/// <summary>The number and name of a project, as other modules show it.</summary>
/// <param name="Number">The project number (the code of the grids and imports).</param>
/// <param name="Name">The project name.</param>
public sealed record ProjectLabel(string Number, string Name);
