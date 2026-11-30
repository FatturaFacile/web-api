<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Author of a chat message.
 */
enum SenderType: string
{
    case User = 'user';
    case Assistant = 'assistant';
    case System = 'system';
    case HumanAgent = 'human_agent';
}
