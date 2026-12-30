// <copyright file="AssociationPaymentLinkOpener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Opens an online payment link for what is still due on an instalment.</summary>
/// <param name="paymentLinks">The payment links.</param>
/// <param name="options">The options.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class AssociationPaymentLinkOpener(
    IRepository<AssociationPaymentLink> paymentLinks,
    IOptions<AssociationOptions> options,
    TimeProvider timeProvider)
{
    private const string LocalProvider = "local";

    /// <summary>The address where a link is paid.</summary>
    /// <param name="link">The link.</param>
    /// <returns>The relative address.</returns>
    public static string PathOf(AssociationPaymentLink link)
    {
        ArgumentNullException.ThrowIfNull(link);
        return $"/local-payment/{link.Id:D}";
    }

    /// <summary>Adds the link. The caller saves the changes.</summary>
    /// <param name="instalment">The instalment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link.</returns>
    public Task<AssociationPaymentLink> OpenAsync(AssociationFeeInstalment instalment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instalment);
        return OpenCoreAsync(instalment, cancellationToken);
    }

    private async Task<AssociationPaymentLink> OpenCoreAsync(AssociationFeeInstalment instalment, CancellationToken cancellationToken)
    {
        if (string.Equals(instalment.Status, AssociationFeeInstalment.PaidStatus, StringComparison.Ordinal)
            || string.Equals(instalment.Status, AssociationFeeInstalment.CancelledStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("associations.instalment_closed", "This fee is already closed.");
        }

        var link = new AssociationPaymentLink
        {
            FeeInstalmentId = instalment.Id,
            Provider = LocalProvider,
            Amount = instalment.Outstanding,
            Status = AssociationPaymentLink.PendingStatus,
            ExpiresAt = timeProvider.GetUtcNow().UtcDateTime.AddHours(options.Value.PaymentLinkHours),
        };
        link.ProviderReference = $"local_{link.Id:N}";

        await paymentLinks.AddAsync(link, cancellationToken).ConfigureAwait(false);
        return link;
    }
}
