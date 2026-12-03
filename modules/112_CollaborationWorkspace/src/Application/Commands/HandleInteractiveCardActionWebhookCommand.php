<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Commands;

use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * A click on Approve or Reject of an approval card, as the chat platform reported it after its signature (Slack) or bearer token (Teams) was verified.
 * The person is identified by the platform account of the request, never by anything inside the card data.
 */
final readonly class HandleInteractiveCardActionWebhookCommand
{
    public function __construct(
        public PlatformType $platform,
        public string $deliveryId,
        public string $action,
        public ?string $comment,
        public string $externalUserId,
        public ?string $externalWorkspaceId = null,
        public ?string $ipAddress = null,
        public ?string $userAgent = null,
        /** The platform expects the new card in the answer to the callback (Teams invoke) instead of an update call. */
        public bool $respondInline = false,
    ) {}
}
