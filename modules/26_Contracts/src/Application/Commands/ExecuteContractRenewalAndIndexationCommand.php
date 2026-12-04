<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class ExecuteContractRenewalAndIndexationCommand
{
    public function __construct(
        public string $contractId,
        public ?string $newEndDate = null,
        public ?string $explicitIndexationPercentage = null,
        public bool $isAutomatic = false,
        public ?string $actorUserId = null,
    ) {}
}
