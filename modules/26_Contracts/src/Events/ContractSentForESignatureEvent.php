<?php

declare(strict_types=1);

namespace Modules\Contracts\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;
use Illuminate\Support\Str;

final readonly class ContractSentForESignatureEvent implements DomainEventInterface
{
    public function __construct(
        public string $contractId,
        public string $workflowId,
        public string $jurisdiction,
        public bool $requiresDoubleSignatureArt1341,
        public string $tenantId,
    ) {}

    public function getEventId(): string
    {
        return (string) Str::uuid7();
    }

    public function getEventName(): string
    {
        return 'contracts.clm.agreement.sent_for_esignature';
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
            'jurisdiction' => $this->jurisdiction,
            'requires_double_signature_art_1341' => $this->requiresDoubleSignatureArt1341,
        ];
    }
}
