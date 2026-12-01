<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Queries;

final readonly class GetContractObligationComplianceQuery
{
    public function __construct(
        public ?string $contractId = null,
        public ?string $ownerUserId = null,
        public ?string $status = null,
        public ?string $obligationType = null,
        public ?int $dueWithinDays = null,
        public int $perPage = 25,
    ) {}
}
