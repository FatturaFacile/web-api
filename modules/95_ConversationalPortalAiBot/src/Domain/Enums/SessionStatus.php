<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Lifecycle of a chat session.
 */
enum SessionStatus: string
{
    case Active = 'active';
    case AwaitingUser = 'awaiting_user';
    case HandedOff = 'handed_off';
    case Resolved = 'resolved';
    case Closed = 'closed';
}
