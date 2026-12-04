<?php

declare(strict_types=1);

namespace Modules\Projects\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;
use Illuminate\Support\Str;

/**
 * The ledger effect of the expected loss of an onerous contract at a period end (OIC 31 / Art. 960e OR): provisionDelta is the change of the provision
 * against the previous valuation run of the project. Positive accrues (debit the provision expense, credit the fund), negative releases it (the reverse).
 */
final readonly class ProjectOnerousProvisionReadyEvent implements DomainEventInterface
{
    public function __construct(
        public string $valuationRunId,
        public string $projectId,
        public string $provisionDelta,
        public string $cumulativeProvision,
        public string $accountingPeriod,
        public string $tenantId,
        public string $companyId,
        public string $eventId = '',
        public string $occurredAt = '',
        public string $expenseAccountCode = '6860',
        public string $fundAccountCode = '2680',
    ) {}

    public function getEventId(): string
    {
        return $this->eventId !== '' ? $this->eventId : (string) Str::uuid7();
    }

    public function getAggregateType(): string
    {
        return 'project';
    }

    public function getAggregateId(): string
    {
        return $this->projectId;
    }

    public function getEventName(): string
    {
        return 'project.onerous_provision.ready';
    }

    public function getTenantId(): string
    {
        return $this->tenantId;
    }

    public function getCompanyId(): string
    {
        return $this->companyId;
    }

    public function toPayload(): array
    {
        return get_object_vars($this);
    }
}
