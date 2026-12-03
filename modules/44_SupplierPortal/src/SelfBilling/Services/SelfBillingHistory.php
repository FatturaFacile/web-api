<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use Illuminate\Database\Eloquent\Model;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingEvent;
use Modules\SupplierPortal\Services\SupplierPortalLedger;

/**
 * History of agreements and runs: one row per step on the history table of the module and one entry on the immutable
 * audit ledger. Payloads hold ids, statuses, numbers and counts, never free text of people.
 */
final readonly class SelfBillingHistory
{
    public function __construct(private SupplierPortalLedger $ledger) {}

    /**
     * @param  array<string, mixed>  $payload
     */
    public function record(string $subjectType, Model $subject, string $event, ?string $fromStatus, ?string $toStatus, ?string $actorId, array $payload = [], string $actorType = 'USER'): SelfBillingEvent
    {
        $entry = SelfBillingEvent::query()->create([
            'tenant_id' => (string) $subject->getAttribute('tenant_id'),
            'subject_type' => $subjectType,
            'subject_id' => (string) $subject->getKey(),
            'event' => $event,
            'from_status' => $fromStatus,
            'to_status' => $toStatus,
            'actor_id' => $actorId,
            'actor_type' => $actorType,
            'ip' => request()->ip(),
            'payload' => $payload === [] ? null : $payload,
        ]);

        $this->ledger->record('SELF_BILLING_'.strtoupper($event), $subject, ['from' => $fromStatus, 'to' => $toStatus, ...$payload]);

        return $entry;
    }
}
