<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Commands;

/**
 * An operator answers inside an open conversation: free text, no template.
 */
final readonly class SendOmnichannelFreeformReplyCommand
{
    public function __construct(public string $threadId, public string $body, public ?string $userId = null) {}
}
