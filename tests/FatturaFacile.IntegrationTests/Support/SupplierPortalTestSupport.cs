// <copyright file="SupplierPortalTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Shared steps of the supplier portal tests.</summary>
public static class SupplierPortalTestSupport
{
    private const string Staff = "/api/v1/supplier-portal";

    /// <summary>Adds one criterion and completes an assessment of the supplier with the given score out of 10.</summary>
    /// <param name="client">The staff client.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="score">The score from 0 to 10.</param>
    /// <returns>A task.</returns>
    public static async Task QualifyAsync(HttpClient client, Guid supplier, int score)
    {
        var criterion = await PostCreatedAsync(client, $"{Staff}/qualification-criteria", new { code = "Q" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(), name = "Quality", weight = "2.00", max_score = 10 });
        var assessment = await PostCreatedAsync(client, $"{Staff}/qualification-assessments", new { supplier_id = supplier, scores = new[] { new { criterion_id = criterion.Id(), score } } });
        using var completed = await client.PostJsonAsync($"{Staff}/qualification-assessments/{assessment.Id()}/complete", new { });
        _ = await completed.ReadJsonExpectingAsync(HttpStatusCode.OK);
    }
}
