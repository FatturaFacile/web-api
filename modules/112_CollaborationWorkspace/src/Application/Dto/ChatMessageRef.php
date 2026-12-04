<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

/**
 * Where a message sent into a chat can be found again to be changed: the conversation (Slack channel, Teams conversation) and the message (ts, activity id).
 */
final readonly class ChatMessageRef
{
    public function __construct(
        public string $channelId,
        public string $messageId,
    ) {}
}
