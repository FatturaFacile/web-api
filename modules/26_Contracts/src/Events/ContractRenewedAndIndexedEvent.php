<?php

declare(strict_types=1);

namespace Modules\Contracts\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;
use Illuminate\Support\Str;

final readonly class ContractRenewedAndIndexedEvent implements DomainEventInterface
{
    public function __construct(
        public string $contractId,
        public string $newEndDate,
        public ?string $newCancellationDate,
        public string $oldTotalValue,
        public string $newTotalValue,
        public string $appliedIndexationPercentage,
        public string $effectiveDate,
        public string $tenantId,
    ) {}

    public function getEventId(): string
    {
        return (string) Str::uuid7();
    }

    public function getEventName(): string
    {
        return 'contracts.clm.agreement.renewed_and_indexed';
    }

    public function getAggregateType(): string
    {
        return 'clm_contract_agreement';
    }

    public function getAggregateId(): string
    {
        return $this->contractId;
    }

    public function getTenantId(): string
    {
        return $this->tenantId;
    }

    public function getCompanyId(): string
    {
        return $this->tenantId;
    }

    public function toPayload(): array
    {
        return [
            'contract_id' => $this->contractId,
            'new_end_date' => $this->newEndDate,
            'new_cancellation_date' => $this->newCancellationDate,
            'old_total_value' => $this->oldTotalValue,
            'new_total_value' => $this->newTotalValue,
            'applied_indexation_percentage' => $this->appliedIndexationPercentage,
            'effective_date' => $this->effectiveDate,
        ];
    }
}
