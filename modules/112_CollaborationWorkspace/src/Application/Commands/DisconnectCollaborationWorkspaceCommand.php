<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Commands;

/**
 * An administrator disconnects a workspace: its tokens are erased and the pending cards of the company stop being actionable.
 */
final readonly class DisconnectCollaborationWorkspaceCommand
{
    public function __construct(
        public string $integrationId,
        public string $userId,
    ) {}
}
