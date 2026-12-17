// <copyright file="ProjectTransition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>A step of the lifecycle of a project.</summary>
public enum ProjectTransition
{
    /// <summary>Draft, planned or approved to active.</summary>
    Start = 0,

    /// <summary>Active to on hold.</summary>
    Pause = 1,

    /// <summary>On hold to active.</summary>
    Resume = 2,

    /// <summary>Active or on hold to completed.</summary>
    Complete = 3,
}
