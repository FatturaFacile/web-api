// <copyright file="GetSwissdecStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetSwissdecStatusQuery"/>: the payroll is not Swissdec certified and does not transmit by itself.</summary>
public sealed class GetSwissdecStatusQueryHandler : IRequestHandler<GetSwissdecStatusQuery, SwissdecStatusDto>
{
    /// <summary>The mode of the payroll: the declarations are recorded, never sent.</summary>
    public const string RecordOnly = "record_only";

    /// <inheritdoc/>
    public Task<SwissdecStatusDto> Handle(GetSwissdecStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new SwissdecStatusDto
        {
            Certified = false,
            Mode = RecordOnly,
            SupportedVersions = SalaryDeclarationVersions.Supported,
            Message = "The payroll is not Swissdec certified: the salary declaration is built and recorded, but it is not sent to the Swissdec channel.",
        });
    }
}
