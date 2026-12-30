// <copyright file="IntercompanyDocumentSignals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The signals of the current scope, kept until the outermost command has finished.
/// </summary>
public sealed class IntercompanyDocumentSignals
{
    private readonly List<IntercompanyDocumentSignal> _pending = [];
    private int _depth;

    /// <summary>Gets a value indicating whether there is something to do.</summary>
    public bool HasPending => _pending.Count > 0;

    /// <summary>Adds a signal once.</summary>
    /// <param name="signal">The signal.</param>
    public void Add(IntercompanyDocumentSignal signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        if (!_pending.Contains(signal))
        {
            _pending.Add(signal);
        }
    }

    /// <summary>Marks the start of a command.</summary>
    public void Enter() => _depth++;

    /// <summary>Marks the end of a command.</summary>
    /// <returns><see langword="true"/> when it was the outermost one.</returns>
    public bool Leave() => --_depth <= 0;

    /// <summary>Forgets the signals.</summary>
    public void Clear() => _pending.Clear();

    /// <summary>Takes the signals.</summary>
    /// <returns>The signals, posted documents before settled ones.</returns>
    public IReadOnlyList<IntercompanyDocumentSignal> Drain()
    {
        IReadOnlyList<IntercompanyDocumentSignal> taken = [.. _pending.OrderBy(s => s.IsPayment)];
        _pending.Clear();
        return taken;
    }
}
