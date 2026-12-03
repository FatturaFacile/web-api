<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Illuminate\Database\Eloquent\Builder;
use Modules\ServiceManagement\Models\Ticket;
use Modules\SoftwareMspOperations\Domain\Enums\ContractStatus;
use Modules\SoftwareMspOperations\Models\MspContract;

/**
 * Finds the prepaid-hours contract that covers a ticket: the one named on the ticket (metadata.msp_contract_id), else the active contract of the
 * customer in force today with hours left, the one that ends first.
 */
final class ContractResolver
{
    public function forTicket(Ticket $ticket, bool $requireBalance = true): ?MspContract
    {
        $named = (string) (($ticket->metadata ?? [])['msp_contract_id'] ?? '');

        if ($named !== '') {
            $contract = MspContract::query()->whereKey($named)->where('status', ContractStatus::ACTIVE->value)->first();

            if ($contract !== null) {
                return $contract;
            }
        }

        if (! filled($ticket->customer_id)) {
            return null;
        }

        $today = now()->toDateString();
        $candidates = MspContract::query()
            ->where('customer_id', $ticket->customer_id)
            ->where('status', ContractStatus::ACTIVE->value)
            ->whereDate('starts_on', '<=', $today)
            ->where(static fn (Builder $query) => $query->whereNull('ends_on')->orWhereDate('ends_on', '>=', $today))
            ->orderByRaw('CASE WHEN ends_on IS NULL THEN 1 ELSE 0 END')
            ->orderBy('ends_on')
            ->orderBy('created_at')
            ->get();

        foreach ($candidates as $contract) {
            if (! $requireBalance || bccomp($contract->balanceHours(), '0', 4) > 0) {
                return $contract;
            }
        }

        return $candidates->first();
    }

    /**
     * Contract that carries the SLA of a ticket: any contract of the customer in force with an SLA matrix, balance or not.
     */
    public function forSla(Ticket $ticket): ?MspContract
    {
        if (! filled($ticket->customer_id)) {
            return null;
        }

        $today = now()->toDateString();

        return MspContract::query()
            ->where('customer_id', $ticket->customer_id)
            ->whereIn('status', [ContractStatus::ACTIVE->value, ContractStatus::DEPLETED->value])
            ->whereNotNull('sla_policy_matrix_id')
            ->whereDate('starts_on', '<=', $today)
            ->where(static fn (Builder $query) => $query->whereNull('ends_on')->orWhereDate('ends_on', '>=', $today))
            ->orderByRaw('CASE WHEN status = ? THEN 0 ELSE 1 END', [ContractStatus::ACTIVE->value])
            ->orderBy('created_at')
            ->first();
    }
}
