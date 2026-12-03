<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Commands;

use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * An "@FatturaFacile" mention or a direct message to the bot: a natural language question for the ERP Copilot, to be answered in the same conversation.
 */
final readonly class HandleCopilotChatQueryCommand
{
    /**
     * @param  array<string, string|null>  $replyContext  thread_ts (Slack), service_url and reply_to_id (Teams)
     */
    public function __construct(
        public PlatformType $platform,
        public string $externalWorkspaceId,
        public string $externalUserId,
        public string $text,
        public string $channelId,
        public array $replyContext = [],
    ) {}
}
