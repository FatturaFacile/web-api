<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * State of a handoff in the customer care queue.
 */
enum HandoffStatus: string
{
    case Queued = 'queued';
    case Assigned = 'assigned';
    case InProgress = 'in_progress';
    case Resolved = 'resolved';
}
