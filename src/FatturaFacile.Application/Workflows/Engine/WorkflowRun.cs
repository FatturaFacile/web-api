// <copyright file="WorkflowRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>The state of an instance while the engine moves it.</summary>
public sealed class WorkflowRun
{
    private readonly HashSet<WorkflowInstanceStep> _added = [];
    private readonly HashSet<WorkflowInstanceStep> _changed = [];
    private readonly List<WorkflowInstanceStep> _steps;

    /// <summary>Initializes a new instance of the <see cref="WorkflowRun"/> class from the instance, the published graph and the existing steps.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="nodes">The nodes.</param>
    /// <param name="transitions">The transitions.</param>
    /// <param name="steps">The steps.</param>
    public WorkflowRun(
        WorkflowInstance instance,
        IReadOnlyList<WorkflowNode> nodes,
        IReadOnlyList<WorkflowTransition> transitions,
        IReadOnlyList<WorkflowInstanceStep> steps)
    {
        ArgumentNullException.ThrowIfNull(instance);
        Instance = instance;
        Nodes = nodes.ToDictionary(n => n.Id);
        Outgoing = transitions.OrderBy(t => t.Priority).ThenBy(t => t.Id).ToLookup(t => t.FromNodeId);
        Incoming = transitions.ToLookup(t => t.ToNodeId);
        _steps = [.. steps];
        Context = WorkflowJson.Element(instance.ContextSnapshotJson);
    }

    /// <summary>Gets the instance.</summary>
    public WorkflowInstance Instance { get; }

    /// <summary>Gets the nodes by id.</summary>
    public IReadOnlyDictionary<Guid, WorkflowNode> Nodes { get; }

    /// <summary>Gets the transitions by source node, by priority.</summary>
    public ILookup<Guid, WorkflowTransition> Outgoing { get; }

    /// <summary>Gets the transitions by target node.</summary>
    public ILookup<Guid, WorkflowTransition> Incoming { get; }

    /// <summary>Gets the steps.</summary>
    public IReadOnlyList<WorkflowInstanceStep> Steps => _steps;

    /// <summary>Gets the steps created in this run.</summary>
    public IReadOnlyCollection<WorkflowInstanceStep> Added => _added;

    /// <summary>Gets the existing steps changed in this run.</summary>
    public IReadOnlyCollection<WorkflowInstanceStep> Changed => _changed;

    /// <summary>Gets the condition context.</summary>
    public JsonElement Context { get; }

    /// <summary>Gets or sets the member whose decision moves the run, when there is one.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets a value indicating whether the path being followed left an approval through a rejection.</summary>
    public bool Rejecting { get; set; }

    /// <summary>Adds a new step.</summary>
    /// <param name="step">The step.</param>
    public void Add(WorkflowInstanceStep step)
    {
        _steps.Add(step);
        _ = _added.Add(step);
    }

    /// <summary>Marks a step as changed.</summary>
    /// <param name="step">The step.</param>
    public void Touch(WorkflowInstanceStep step)
    {
        if (!_added.Contains(step))
        {
            _ = _changed.Add(step);
        }
    }

    /// <summary>The steps of the latest entry into a node.</summary>
    /// <param name="nodeId">The node id.</param>
    /// <returns>The result.</returns>
    public IReadOnlyList<WorkflowInstanceStep> LatestActivation(Guid nodeId)
    {
        List<WorkflowInstanceStep> ofNode = [.. _steps.Where(s => s.WorkflowNodeId == nodeId)];
        return ofNode.Count == 0 ? [] : [.. ofNode.Where(s => s.Activation == ofNode.Max(o => o.Activation))];
    }
}
