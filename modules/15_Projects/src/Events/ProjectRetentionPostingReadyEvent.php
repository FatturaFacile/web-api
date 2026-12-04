<?php

declare(strict_types=1);

namespace Modules\Projects\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;
use Illuminate\Support\Str;

/**
 * The ledger effect of a guarantee retention movement of a billing contract (ritenuta a garanzia): the amount withheld from a milestone invoice moves from
 * the trade receivable to the retention receivable (not collectible until the release rule is met); its release moves it back, ready to be collected.
 */
final readonly class ProjectRetentionPostingReadyEvent implements DomainEventInterface
{
    public const string WITHHELD = 'withheld';

    public const string RELEASED = 'released';

    public function __construct(
        public string $retentionEntryId,
        public string $projectId,
        public string $movement,
        public string $amount,
        public string $entryDate,
        public string $tenantId,
        public string $companyId,
        public string $eventId = '',
        public string $occurredAt = '',
        public string $retentionAccountCode = '1190',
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
        return 'project.retention.posting_ready';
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
