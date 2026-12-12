// <copyright file="ScannerProfileLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// The check of a scanner profile that reads the database: the unique code.
/// </summary>
/// <param name="profiles">The profiles.</param>
public sealed class ScannerProfileLookups(IRepository<ScannerProfile> profiles)
{
    /// <summary>
    /// Checks that the code is not used by another profile.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="code">The code.</param>
    /// <param name="profileId">The profile being changed, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckCodeAsync(ICollection<ValidationFailure> failures, Optional<string?> code, Guid? profileId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCodeCoreAsync(failures, code, profileId, cancellationToken);
    }

    private async Task CheckCodeCoreAsync(ICollection<ValidationFailure> failures, Optional<string?> code, Guid? ignored, CancellationToken cancellationToken)
    {
        if (code.Value is { Length: > 0 and <= ScannerProfile.CodeMaxLength } text
            && await profiles.AnyAsync(p => p.Code == text && p.Id != ignored, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}
