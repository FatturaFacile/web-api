<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class SignContractPrimaryCommand
{
    public function __construct(
        public string $contractId,
        public ?string $signerName = null,
        public ?string $actorUserId = null,
    ) {}
}
