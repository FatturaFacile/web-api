<?php

declare(strict_types=1);

namespace Modules\ServiceManagement\Contracts;

use Carbon\CarbonInterface;
use Modules\ServiceManagement\Models\Ticket;

/**
 * Optional coverage of the time logged on a ticket by a prepaid arrangement outside the service contracts (the MSP prepaid-hours contracts, Mod 281).
 * When a provider is bound and it covers the ticket, it applies its own rules (grace, rounding, multipliers) and the time logger leaves the
 * service contract hour bank alone for that time.
 */
interface ExternalTimeCoverageInterface
{
    /**
     * Covers the time of a time entry. Returns null when no arrangement covers the ticket (the service contract bank then applies);
     * otherwise `covered_hours` (hours worked that the arrangement paid, at most the hours logged) and the id of its ledger entry.
     *
     * @return array{covered_hours: string, reference_id: string|null}|null
     */
    public function cover(Ticket $ticket, string $timeEntryId, int $minutes, CarbonInterface $workedAt, ?string $technicianId, ?string $description, ?string $actorUserId): ?array;
}
