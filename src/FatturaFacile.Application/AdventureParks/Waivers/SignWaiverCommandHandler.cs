// <copyright file="SignWaiverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Tickets;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// Handles <see cref="SignWaiverCommand"/>: the signer and the minors become the participants of the ticket, each with the harness
/// size recommended for their measures (or the closest one left on the booking), the ticket moves to WAIVER_SIGNED and the evidence
/// of the signing is stored: IP address, user agent, time, language and the version of the text.
/// </summary>
/// <param name="access">Opens the booking of the link.</param>
/// <param name="settings">The parameters of the park.</param>
/// <param name="lines">The harnesses held by the tickets.</param>
/// <param name="participants">The participants.</param>
/// <param name="waivers">The signed waivers.</param>
/// <param name="reader">Reads the ticket back.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SignWaiverCommandHandler(
    WaiverAccess access,
    ParkSettingsReader settings,
    IRepository<TicketLine> lines,
    IRepository<TicketParticipant> participants,
    IRepository<SafetyWaiver> waivers,
    TicketReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SignWaiverCommand, SignedWaiverDto>
{
    private const int UserAgentMaxLength = 500;

    /// <inheritdoc/>
    public Task<SignedWaiverDto> Handle(SignWaiverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<Person> People(SignWaiverCommand command)
    {
        var signer = command.Signer!;
        List<Person> people;
        people=[
            new(
                signer.FullName!,
                IsSigner: true,
                signer.BirthDate,
                signer.HeightCm!.Value,
                signer.WeightKg!.Value,
                signer.FiscalCode,
                signer.Phone,
                signer.Email),
            ..(command.Minors ?? []).Select(m => new Person(
                m.FullName!,
                IsSigner: false,
                m.BirthDate,
                m.HeightCm!.Value,
                m.WeightKg!.Value,
                FiscalCode: null,
                Phone: null,
                Email: null)),
        ];
        return people;
    }

    private async Task<SignedWaiverDto> HandleCoreAsync(SignWaiverCommand command, CancellationToken cancellationToken)
    {
        var ticket = await access.OpenAsync(command.Token, cancellationToken).ConfigureAwait(false);
        var ticketId = ticket.Id;
        if (await waivers.AnyAsync(w => w.TicketId == ticketId, cancellationToken).ConfigureAwait(false))
        {
            throw AdventureParksErrors.AlreadySigned(ticket.BookingCode);
        }

        var people = People(command);
        ticket.MarkWaiverSigned(people.Count);
        var booked = (await lines.ListAsync(l => l.TicketId == ticketId, cancellationToken).ConfigureAwait(false)).Select(l => (l.Size, l.Quantity));
        var sizes = HarnessSizeAllocator.Allocate([.. people.Select(p => SizeRecommender.Recommend(p.HeightCm, p.WeightKg))], booked);
        for (var index = 0; index < people.Count; index++)
        {
            var person = people[index];
            await participants.AddAsync(
                new TicketParticipant(ticketId, person.FullName)
                {
                    IsMinor = !person.IsSigner,
                    IsSigner = person.IsSigner,
                    BirthDate = person.BirthDate,
                    HeightCm = person.HeightCm,
                    WeightKg = person.WeightKg,
                    Size = sizes[index],
                    FiscalCode = person.FiscalCode,
                    Phone = person.Phone,
                    Email = person.Email,
                },
                cancellationToken).ConfigureAwait(false);
        }

        await waivers.AddAsync(await NewWaiverAsync(command, ticketId, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var fresh = await reader.FreshAsync(ticketId, cancellationToken).ConfigureAwait(false);
        return new SignedWaiverDto(IsSigned: true, ticket.PublicToken, fresh.Participants);
    }

    private async Task<SafetyWaiver> NewWaiverAsync(SignWaiverCommand command, Guid ticketId, CancellationToken cancellationToken)
    {
        var signer = command.Signer!;
        var version = (await settings.GetAsync(cancellationToken).ConfigureAwait(false)).WaiverVersionId;
        return new SafetyWaiver(ticketId, signer.FullName!, command.SignatureData!, version, clock.UtcNow)
        {
            SignerFiscalCode = signer.FiscalCode,
            SignerPhone = signer.Phone,
            SignerEmail = signer.Email,
            SignerBirthDate = signer.BirthDate,
            SignerHeightCm = signer.HeightCm,
            SignerWeightKg = signer.WeightKg,
            IpAddress = command.IpAddress,
            UserAgent = command.UserAgent is { Length: > UserAgentMaxLength } agent ? agent[..UserAgentMaxLength] : command.UserAgent,
            Locale = WaiverLocales.Resolve(command.Locale),
            AcceptedRules = true,
        };
    }

    private sealed record Person(
        string FullName,
        bool IsSigner,
        DateOnly? BirthDate,
        decimal HeightCm,
        decimal WeightKg,
        string? FiscalCode,
        string? Phone,
        string? Email);
}
