<?php

declare(strict_types=1);

namespace Modules\Projects\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;

/**
 * Approved billable hours or expense lines of a project entered the billing queue (Mod 080 feeding Mod 081): their
 * billing status is ReadyToBill. The event only announces them: invoicing reads the queue (GetUnbilledProjectHoursQuery).
 */
final readonly class ProjectBillableHoursReadyEvent implements DomainEventInterface
{
    /**
     * @param  string  $source  timesheet or expense
     */
    public function __construct(
        public string $projectId,
        public string $source,
        public string $sourceId,
        public string $hours,
        public string $amount,
        public string $tenantId,
        public string $companyId,
    ) {}

    public function getEventName(): string
    {
        return 'project.billable_hours_ready';
    }

    public function getAggregateType(): string
    {
        return 'project';
    }

    public function getAggregateId(): string
    {
        return $this->projectId;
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
        return [
            'project_id' => $this->projectId,
            'source' => $this->source,
            'source_id' => $this->sourceId,
            'hours' => $this->hours,
            'amount' => $this->amount,
        ];
    }
}
