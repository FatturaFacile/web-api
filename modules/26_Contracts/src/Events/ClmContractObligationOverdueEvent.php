<?php

declare(strict_types=1);

namespace Modules\Contracts\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;
use Illuminate\Support\Str;

final readonly class ClmContractObligationOverdueEvent implements DomainEventInterface
{
    public function __construct(
        public string $obligationId,
        public string $contractId,
        public string $title,
        public string $dueDate,
        public ?string $ownerUserId,
        public string $tenantId,
    ) {}

    public function getEventId(): string
    {
        return (string) Str::uuid7();
    }

    public function getEventName(): string
    {
        return 'contracts.clm.obligation.overdue';
    }

    public function getAggregateType(): string
    {
        return 'clm_contract_obligation';
    }

    public function getAggregateId(): string
    {
        return $this->obligationId;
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
            'obligation_id' => $this->obligationId,
            'contract_id' => $this->contractId,
            'title' => $this->title,
            'due_date' => $this->dueDate,
            'owner_user_id' => $this->ownerUserId,
        ];
    }
}
