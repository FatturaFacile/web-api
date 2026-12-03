<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Services;

use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Domain\Enums\RmaStatus;
use Modules\RmaEngine\Events\RmaStatusChanged;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaStatusHistoryEntry;

/**
 * Enforces the lifecycle of a return, stamps the matching timestamp, appends the status history and announces the change.
 * Must run inside the transaction of the command that triggers the move, on a row locked for update.
 */
final readonly class RmaStateMachine
{
    private const array Timestamps = [
        'approved' => 'approved_at',
        'in_transit' => 'in_transit_at',
        'received' => 'received_at',
        'inspected' => 'inspected_at',
        'settled' => 'settled_at',
        'rejected' => 'rejected_at',
    ];

    public function __construct(private RmaLedger $ledger) {}

    /**
     * @param  array<string, mixed>  $metadata
     */
    public function transition(RmaAuthorization $rma, RmaStatus $target, ?string $actorId, ?string $note = null, array $metadata = []): RmaAuthorization
    {
        $from = $rma->status;

        if (! $from->canMoveTo($target)) {
            throw RmaError::on('status', 'transition', ['from' => $from->value, 'to' => $target->value]);
        }

        $attributes = ['status' => $target, 'updated_by' => $actorId];
        $column = self::Timestamps[$target->value] ?? null;

        if ($column !== null) {
            $attributes[$column] = now();
        }

        $rma->update($attributes);

        RmaStatusHistoryEntry::create([
            'tenant_id' => $rma->tenant_id,
            'rma_id' => $rma->id,
            'from_status' => $from->value,
            'to_status' => $target->value,
            'actor_id' => $actorId,
            'note' => $note,
            'metadata' => $metadata === [] ? null : $metadata,
        ]);

        $this->ledger->record('rma.'.$target->value, $rma, ['from' => $from->value, 'to' => $target->value]);
        RmaStatusChanged::dispatch($rma->id, (string) $rma->tenant_id, $from, $target);

        return $rma;
    }

    /**
     * Records the first status of a new return (no previous status).
     */
    public function open(RmaAuthorization $rma, ?string $actorId): void
    {
        RmaStatusHistoryEntry::create([
            'tenant_id' => $rma->tenant_id,
            'rma_id' => $rma->id,
            'from_status' => null,
            'to_status' => RmaStatus::Requested->value,
            'actor_id' => $actorId,
        ]);
        $this->ledger->record('rma.requested', $rma, ['channel' => $rma->return_channel->value]);
    }
}
