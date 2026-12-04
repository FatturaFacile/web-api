<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Application\Services\HourLedgerService;
use Modules\SoftwareMspOperations\Application\Services\TicketLookup;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;

/**
 * An entry of the hours ledger of a contract.
 *
 * @mixin TicketTimeDeduction
 */
final class DeductionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'msp_contract_id' => $this->msp_contract_id,
            'ticket_id' => $this->ticket_id,
            'ticket_number' => $this->ticket_id !== null ? app(TicketLookup::class)->numberOf((string) $this->ticket_id) : null,
            'kind' => $this->kind->value,
            'worked_at' => $this->worked_at->toIso8601String(),
            'raw_minutes' => $this->raw_minutes,
            'grace_applied' => $this->grace_applied,
            'rounded_minutes' => $this->rounded_minutes,
            'time_band' => $this->time_band?->value,
            'priority' => $this->priority?->value,
            'multiplier' => (float) $this->getRawOriginal('multiplier'),
            'deducted_hours' => (float) $this->getRawOriginal('deducted_hours'),
            'credited_hours' => (float) $this->getRawOriginal('credited_hours'),
            'balance_after' => (float) $this->getRawOriginal('balance_after'),
            'description' => $this->description,
            'reason' => $this->reason,
            'reverses_id' => $this->reverses_id,
            'is_reversed' => app(HourLedgerService::class)->isReversed((string) $this->id),
            'technician_id' => $this->technician_id,
            'operator_user_id' => $this->operator_user_id,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
