<?php

declare(strict_types=1);

namespace Modules\Contracts\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;
use Illuminate\Support\Str;

final readonly class ContractSignedEvent implements DomainEventInterface
{
    public function __construct(
        public string $contractId,
        public string $workflowId,
        public bool $doubleSignatureArt1341Completed,
        public string $tenantId,
    ) {}

    public function getEventId(): string
    {
        return (string) Str::uuid7();
    }

    public function getEventName(): string
    {
        return 'contracts.clm.agreement.signed';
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
            'workflow_id' => $this->workflowId,
            'double_signature_art_1341_completed' => $this->doubleSignatureArt1341Completed,
        ];
    }
}
