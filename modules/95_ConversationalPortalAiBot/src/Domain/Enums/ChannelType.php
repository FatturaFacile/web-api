<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Channel a conversation arrives through.
 */
enum ChannelType: string
{
    case Portal = 'portal';
    case Web = 'web';
    case Whatsapp = 'whatsapp';
    case Telegram = 'telegram';
}
