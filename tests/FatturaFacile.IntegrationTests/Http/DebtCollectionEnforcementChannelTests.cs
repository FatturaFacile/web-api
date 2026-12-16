// <copyright file="DebtCollectionEnforcementChannelTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Infrastructure.DebtCollection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The stand-in channel to the enforcement offices.</summary>
public sealed class DebtCollectionEnforcementChannelTests
{
    [Fact]
    public async Task LoggingChannel_RecordsTheSubmission_WithoutAReference()
    {
        var channel = new LoggingEnforcementSubmissionChannel(NullLogger<LoggingEnforcementSubmissionChannel>.Instance);
        var submission = new EnforcementSubmission(Guid.NewGuid(), "BB-2025-00001", new DossierOfficeSnapshot("Amt", null, null, null, null, null), "de", new byte[] { 1 }, new byte[] { 2 });

        var result = await channel.SubmitAsync(submission, CancellationToken.None);
        var withoutOffice = await channel.SubmitAsync(submission with { Office = null }, CancellationToken.None);

        Assert.True(result.Accepted);
        Assert.Null(result.Reference);
        Assert.True(withoutOffice.Accepted);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => channel.SubmitAsync(null!, CancellationToken.None));
    }
}
