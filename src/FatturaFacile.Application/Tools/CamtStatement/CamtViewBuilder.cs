// <copyright file="CamtViewBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>Numbers the statements and movements of the documents and puts the movements in date order.</summary>
internal sealed class CamtViewBuilder
{
    private readonly List<CamtStatementDto> _statements = [];
    private readonly List<CamtMovementDto> _movements = [];
    private int _skipped;

    /// <summary>Counts a document that was left out.</summary>
    public void Skip() => _skipped++;

    /// <summary>Adds the statements of a document.</summary>
    /// <param name="document">The statements with their movements.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">There are too many movements.</exception>
    public void Add(IReadOnlyList<CamtParsedStatement> document)
    {
        foreach (var parsed in document)
        {
            var index = _statements.Count;
            _statements.Add(parsed.Header with { Index = index });
            if (_movements.Count + parsed.Movements.Count > CamtLimits.MaxMovements)
            {
                throw CamtErrors.TooLarge();
            }

            foreach (var movement in parsed.Movements)
            {
                _movements.Add(movement with { Row = _movements.Count, Statement = index });
            }
        }
    }

    /// <summary>Builds the answer.</summary>
    /// <returns>The statements and their movements, oldest first.</returns>
    public CamtViewDto Build() =>
        new(_statements, [.. _movements.OrderBy(m => m.BookingDate ?? m.ValueDate).ThenBy(m => m.Row)], _skipped);
}
