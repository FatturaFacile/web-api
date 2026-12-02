<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class LinkContractToExternalModuleCommand
{
    public const string ACTION_ATTACH = 'attach';

    public const string ACTION_DETACH = 'detach';

    public function __construct(
        public string $action,
        public string $contractId,
        public ?string $moduleCode = null,
        public ?string $linkedEntityId = null,
        public bool $syncIndexation = true,
        public ?string $linkId = null,
        public ?string $actorUserId = null,
    ) {}
}
