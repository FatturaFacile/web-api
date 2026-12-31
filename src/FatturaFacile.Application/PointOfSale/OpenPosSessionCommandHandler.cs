// <copyright file="OpenPosSessionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="OpenPosSessionCommand"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="sessions">The shifts.</param>
/// <param name="currentUser">The cashier.</param>
/// <param name="clock">The clock.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OpenPosSessionCommandHandler(IRepository<PosTerminal> terminals, IRepository<PosSession> sessions, ICurrentUserService currentUser, IDateTimeProvider clock, PosPresenter presenter, IUnitOfWork unitOfWork) : IRequestHandler<OpenPosSessionCommand, PosSessionDto>
{
    /// <inheritdoc/>
    public Task<PosSessionDto> Handle(OpenPosSessionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Parameters(PosTerminal terminal) =>
        new(StringComparer.Ordinal) { ["terminal"] = terminal.TerminalCode };

    private static BusinessRuleViolationException AlreadyOpen(PosTerminal terminal) =>
        new("pos_session_already_open", "The terminal already has an open session.", Parameters(terminal));

    private async Task<PosSessionDto> HandleCoreAsync(OpenPosSessionCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new ForbiddenAccessException("A signed-in user is required.");
        var terminal = await terminals.GetByIdAsync(request.PosTerminalId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new FieldRuleViolationException("pos_reference_not_found", "pos_terminal_id", "The selected record does not exist.");
        if (request.ClientOfflineUuid is { } key)
        {
            var existing = (await sessions.ListAsync(s => s.ClientOfflineUuid == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            if (existing is not null)
            {
                return await presenter.SessionAsync(existing, cancellationToken).ConfigureAwait(false);
            }
        }

        if (!terminal.IsActive)
        {
            throw new BusinessRuleViolationException("pos_terminal_inactive", "The terminal is not active.");
        }

        if (terminal.WarehouseId is null)
        {
            throw new BusinessRuleViolationException("pos_terminal_without_warehouse", "The terminal has no warehouse assigned.");
        }

        var held = await sessions.AnyAsync(
            s => s.PosTerminalId == terminal.Id && (s.Status == PosSessionStatuses.Open || s.Status == PosSessionStatuses.ClosingControl),
            cancellationToken).ConfigureAwait(false);
        if (held)
        {
            throw AlreadyOpen(terminal);
        }

        var session = new PosSession
        {
            PosTerminalId = terminal.Id,
            UserId = userId,
            OpenedAt = clock.UtcNow,
            OpeningFloat = Math.Round(request.OpeningCashFloat!.Value, 2, MidpointRounding.AwayFromZero),
            ClientOfflineUuid = request.ClientOfflineUuid,
        };
        await sessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            // Another request opened the till between the check and the insert.
            throw new ConflictException("pos_session_already_open", "The terminal already has an open session.", Parameters(terminal));
        }

        return await presenter.SessionAsync(session, cancellationToken).ConfigureAwait(false);
    }
}
