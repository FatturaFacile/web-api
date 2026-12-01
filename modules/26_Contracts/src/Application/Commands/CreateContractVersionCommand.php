<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class CreateContractVersionCommand
{
    /**
     * @param  array<string, mixed>|null  $diffPayload
     */
    public function __construct(
        public string $contractId,
        public string $changeSummary,
        public ?array $diffPayload = null,
        public ?string $documentFileId = null,
        public ?string $actorUserId = null,
    ) {}
}
