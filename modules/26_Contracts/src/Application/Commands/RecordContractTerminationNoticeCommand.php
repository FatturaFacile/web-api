<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class RecordContractTerminationNoticeCommand
{
    public function __construct(
        public string $contractId,
        public string $noticeSentDate,
        public string $noticeMethod,
        public ?string $protocolReference = null,
        public ?string $attachmentId = null,
        public bool $strictDeadlineCheck = false,
        public ?string $actorUserId = null,
    ) {}
}
