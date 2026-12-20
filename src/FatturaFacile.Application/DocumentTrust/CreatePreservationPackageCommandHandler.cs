// <copyright file="CreatePreservationPackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="CreatePreservationPackageCommand"/>: the package starts open and empty.</summary>
/// <param name="packages">The packages.</param>
/// <param name="access">Who may do what.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePreservationPackageCommandHandler(
    IRepository<PreservationPackage> packages,
    TrustAccess access,
    PreservationPackagePresenter presenter,
    TrustAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePreservationPackageCommand, PreservationPackageDto>
{
    /// <inheritdoc/>
    public Task<PreservationPackageDto> Handle(CreatePreservationPackageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationPackageDto> HandleCoreAsync(CreatePreservationPackageCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var package = new PreservationPackage
        {
            DocumentClass = request.DocumentClass!,
            Name = request.Name!.Trim(),
            Status = PreservationPackageStatuses.Open,
            PeriodFrom = request.PeriodFrom,
            PeriodTo = request.PeriodTo,
        };
        await packages.AddAsync(package, cancellationToken).ConfigureAwait(false);
        await audit.AppendPackageAsync(
            TrustAudit.PackageCreated,
            package,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = package.Name, ["document_class"] = package.DocumentClass },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(package, cancellationToken).ConfigureAwait(false);
    }
}
