<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class SendContractForESignatureCommand
{
    public function __construct(
        public string $contractId,
        public string $signerName,
        public string $signerEmail,
        public ?string $jurisdictionOverride = null,
        public ?string $actorUserId = null,
    ) {}
}
