<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Commands;

use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * Links pasted in a chat (Slack link_shared, Teams messaging extension link unfurling) to preview as rich cards for the person who pasted them.
 */
final readonly class UnfurlErpEntityLinkInChatCommand
{
    /**
     * @param  list<string>  $urls
     */
    public function __construct(
        public PlatformType $platform,
        public string $externalWorkspaceId,
        public string $externalUserId,
        public array $urls,
    ) {}
}
