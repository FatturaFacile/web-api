// <copyright file="LedgerNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The budget, the earned and planned value and the cost of one task (WBS node) while a snapshot is computed.</summary>
public sealed class LedgerNode
{
    /// <summary>Gets or sets the task.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the label: the WBS code and the title.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the parent task.</summary>
    public Guid? Parent { get; set; }

    /// <summary>Gets or sets a value indicating whether the node is a work package with estimated hours.</summary>
    public bool IsLeaf { get; set; }

    /// <summary>Gets or sets the budget at completion.</summary>
    public decimal Bac { get; set; }

    /// <summary>Gets or sets the planned value.</summary>
    public decimal Pv { get; set; }

    /// <summary>Gets or sets the earned value.</summary>
    public decimal Ev { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal Ac { get; set; }

    /// <summary>Gets or sets the committed cost.</summary>
    public decimal Committed { get; set; }
}
