<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Carbon\CarbonInterface;
use Modules\ServiceManagement\Contracts\ExternalTimeCoverageInterface;
use Modules\ServiceManagement\Models\Ticket;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;

/**
 * Hook of the helpdesk time logger into the prepaid-hours contracts: the time logged on a ticket of a customer with an active contract is deducted from
 * its balance with the grace, rounding and multiplier rules of that contract. What the balance cannot pay stays billable on the ticket.
 */
final class MspTimeCoverage implements ExternalTimeCoverageInterface
{
    public function __construct(private readonly ContractResolver $contracts, private readonly HourLedgerService $ledger) {}

    public function cover(Ticket $ticket, string $timeEntryId, int $minutes, CarbonInterface $workedAt, ?string $technicianId, ?string $description, ?string $actorUserId): ?array
    {
        $contract = $this->contracts->forTicket($ticket);

        if ($contract === null) {
            return null;
        }

        try {
            $outcome = $this->ledger->deductTicketTime(
                $contract,
                (string) $ticket->id,
                $timeEntryId,
                $minutes,
                $workedAt,
                TicketPriority::fromTicket($ticket->priority),
                $technicianId,
                $description,
                $actorUserId,
            );
        } catch (MspException) {
            // The contract stopped being active under our feet (lost the race for the last hours): the time is billable instead.
            return null;
        }

        $worked = bcdiv((string) $minutes, '60', 2);
        $covered = Decimal::round(Decimal::mul($worked, $outcome->coveredRatio(), 8), 2);

        return ['covered_hours' => Decimal::min($covered, $worked), 'reference_id' => (string) $outcome->entry->id];
    }
}
