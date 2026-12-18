// <copyright file="StubProjectLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// An in-memory <see cref="IProjectLookup"/> for the tests of the modules that reference a project. It accepts every project
/// until <see cref="AcceptAll"/> is turned off; then only the projects added with <see cref="Add"/> exist.
/// </summary>
public sealed class StubProjectLookup : IProjectLookup
{
    private readonly Dictionary<Guid, ProjectLabel> _known = [];

    /// <summary>Gets or sets a value indicating whether every project identifier is treated as existing.</summary>
    public bool AcceptAll { get; set; } = true;

    /// <summary>Adds a project.</summary>
    /// <param name="number">The project number.</param>
    /// <param name="name">The project name.</param>
    /// <returns>The identifier of the project.</returns>
    public Guid Add(string number, string name = "Project")
    {
        var id = Guid.CreateVersion7();
        _known[id] = new ProjectLabel(number, name);
        return id;
    }

    /// <inheritdoc/>
    public Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken) =>
        Task.FromResult(AcceptAll || _known.ContainsKey(projectId));

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<Guid, ProjectLabel>> LabelsAsync(IEnumerable<Guid> projectIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(projectIds);
        return Task.FromResult<IReadOnlyDictionary<Guid, ProjectLabel>>(projectIds.Where(_known.ContainsKey).Distinct().ToDictionary(id => id, id => _known[id]));
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, Guid>> IdsByNumberAsync(IEnumerable<string> numbers, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(numbers);
        var wanted = numbers.ToHashSet(StringComparer.Ordinal);
        return Task.FromResult<IReadOnlyDictionary<string, Guid>>(_known.Where(p => wanted.Contains(p.Value.Number)).ToDictionary(p => p.Value.Number, p => p.Key, StringComparer.Ordinal));
    }
}
