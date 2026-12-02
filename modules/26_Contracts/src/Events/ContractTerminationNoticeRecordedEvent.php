<?php

declare(strict_types=1);

namespace Modules\Contracts\Events;

use Enterprise\EventBus\Contracts\DomainEventInterface;
use Illuminate\Support\Str;

final readonly class ContractTerminationNoticeRecordedEvent implements DomainEventInterface
{
    public function __construct(
        public string $contractId,
        public string $noticeSentDate,
        public string $noticeMethod,
        public bool $isLateNotice,
        public string $tenantId,
    ) {}

    public function getEventId(): string
    {
        return (string) Str::uuid7();
    }

    public function getEventName(): string
    {
        return 'contracts.clm.agreement.termination_notice_recorded';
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
            'notice_sent_date' => $this->noticeSentDate,
            'notice_method' => $this->noticeMethod,
            'is_late_notice' => $this->isLateNotice,
        ];
    }
}
