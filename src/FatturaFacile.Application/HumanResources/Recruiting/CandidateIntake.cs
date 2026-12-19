// <copyright file="CandidateIntake.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The rules shared by every way a candidate application enters the system: its reference and the check for a second application.</summary>
/// <param name="applications">The candidate applications.</param>
/// <param name="protector">The protector of personal data.</param>
public sealed class CandidateIntake(IRepository<CandidateApplication> applications, ISecretProtector protector)
{
    private const string ReferenceAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Refuses a second open application of the same e-mail address for an opening.</summary>
    /// <param name="openingId">The job opening.</param>
    /// <param name="email">The e-mail address in lower case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The candidate applied already.</exception>
    public async Task EnsureNotDuplicateAsync(Guid openingId, string email, CancellationToken cancellationToken)
    {
        var open = await applications.ListAsync(x => x.JobOpeningId == openingId && x.Stage != ApplicationStages.Rejected, cancellationToken).ConfigureAwait(false);
        if (open.Any(x => x.AnonymizedAt == null && x.Email != null && string.Equals(protector.Unprotect(x.Email), email, StringComparison.OrdinalIgnoreCase)))
        {
            throw RecruitingOpeningErrors.DuplicateApplication();
        }
    }

    /// <summary>Draws a reference that no other application has.</summary>
    /// <param name="now">The current instant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reference.</returns>
    public async Task<string> NextReferenceAsync(DateTime now, CancellationToken cancellationToken)
    {
        while (true)
        {
            var reference = $"APP-{now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{RandomNumberGenerator.GetString(ReferenceAlphabet, 6)}";
            if (!await applications.AnyAsync(x => x.Reference == reference, cancellationToken).ConfigureAwait(false))
            {
                return reference;
            }
        }
    }
}
