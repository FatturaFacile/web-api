// <copyright file="DocumentStatusMachine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// State machine shared by the statuses of the sales documents (Laravel "DocumentStatusMachine"): the table lists the
/// statuses each status may move to; staying in the same status is always allowed, so repeating an operation is
/// harmless. A status outside the vocabulary never moves.
/// </summary>
public sealed class DocumentStatusMachine
{
    private readonly Dictionary<string, string[]> _transitions;

    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentStatusMachine"/> class.
    /// </summary>
    /// <param name="transitions">The statuses each status may move to (every status of the vocabulary is a key).</param>
    public DocumentStatusMachine(IReadOnlyDictionary<string, IReadOnlyList<string>> transitions)
    {
        ArgumentNullException.ThrowIfNull(transitions);
        _transitions = transitions.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray(), StringComparer.Ordinal);
        Statuses = [.. transitions.Keys];
    }

    /// <summary>
    /// Gets every status of the vocabulary, in declaration order.
    /// </summary>
    public IReadOnlyList<string> Statuses { get; }

    /// <summary>
    /// Determines whether a status belongs to the vocabulary.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the status is known.</returns>
    public bool IsKnown(string? status) => status is not null && _transitions.ContainsKey(status);

    /// <summary>
    /// Determines whether a document whose stored status is <paramref name="from"/> may move to <paramref name="to"/>.
    /// </summary>
    /// <param name="from">The stored status.</param>
    /// <param name="to">The target status.</param>
    /// <returns><see langword="true"/> when the move is allowed (or both statuses are the same known status).</returns>
    public bool Allows(string? from, string to) =>
        from is not null
        && _transitions.TryGetValue(from, out var targets)
        && (string.Equals(from, to, StringComparison.Ordinal) || Array.Exists(targets, target => string.Equals(target, to, StringComparison.Ordinal)));

    /// <summary>
    /// Determines whether a status is final (it cannot move anywhere).
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the status is known and has no target.</returns>
    public bool IsFinal(string status) => _transitions.TryGetValue(status, out var targets) && targets.Length == 0;
}
