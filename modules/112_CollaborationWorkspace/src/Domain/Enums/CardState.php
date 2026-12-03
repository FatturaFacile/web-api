<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Domain\Enums;

/**
 * Where an interactive approval card stands: waiting for a click, decided in the chat, or closed without a decision of the chat.
 */
enum CardState: string
{
    case PendingAction = 'pending_action';
    case ApprovedInChat = 'approved_in_chat';
    case RejectedInChat = 'rejected_in_chat';
    case Expired = 'expired';

    public function isFinal(): bool
    {
        return $this !== self::PendingAction;
    }
}
