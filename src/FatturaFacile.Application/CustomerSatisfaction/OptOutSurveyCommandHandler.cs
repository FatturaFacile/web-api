// <copyright file="OptOutSurveyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Records the opt-out once; an old or answered link still works.
/// </summary>
/// <param name="access">The anonymous access.</param>
/// <param name="optOuts">The opt-outs.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OptOutSurveyCommandHandler(SurveyPublicAccess access, IRepository<SurveyOptOut> optOuts, IUnitOfWork unitOfWork)
    : IRequestHandler<OptOutSurveyCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(OptOutSurveyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(OptOutSurveyCommand request, CancellationToken cancellationToken)
    {
        var dispatch = await access.FindAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var customerId = dispatch.CustomerId;
        if (!await optOuts.AnyAsync(o => o.CustomerId == customerId && o.Channel == null, cancellationToken).ConfigureAwait(false))
        {
            var optOut = new SurveyOptOut { CustomerId = customerId, Reason = "link" };
            optOut.AssignTenant(dispatch.TenantId);
            await optOuts.AddAsync(optOut, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return true;
    }
}
