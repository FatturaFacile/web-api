<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Commands;

/**
 * Sends the approval card of a pending step of the approval engine (Mod 006) to the person who has to decide it, on every chat platform the company
 * connected and the person linked.
 */
final readonly class SendTeamsOrSlackAdaptiveApprovalCardCommand
{
    public function __construct(
        public string $tenantId,
        public string $stepId,
    ) {}
}
