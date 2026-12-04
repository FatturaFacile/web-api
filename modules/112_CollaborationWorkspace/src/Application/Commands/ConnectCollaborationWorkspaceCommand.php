<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Commands;

use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * An administrator finishes the OAuth2 consent of a workspace: the authorisation code and the anti CSRF state returned by the provider.
 */
final readonly class ConnectCollaborationWorkspaceCommand
{
    public function __construct(
        public string $tenantId,
        public string $userId,
        public PlatformType $platform,
        public string $code,
        public string $state,
    ) {}
}
