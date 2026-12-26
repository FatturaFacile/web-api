// <copyright file="WorkflowSubjectTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>A document type that can go through approval.</summary>
/// <param name="Code">The subject type.</param>
/// <param name="Module">The module of the documents.</param>
/// <param name="Registered">Whether approvals of this type can be started.</param>
public sealed record WorkflowSubjectTypeDto(string Code, string Module, bool Registered);
