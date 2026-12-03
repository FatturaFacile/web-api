<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Commands;

use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

final readonly class UnlinkCollaborationIdentityCommand
{
    public function __construct(
        public string $userId,
        public PlatformType $platform,
    ) {}
}
