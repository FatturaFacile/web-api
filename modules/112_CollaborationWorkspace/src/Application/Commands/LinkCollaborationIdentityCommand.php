<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Commands;

use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * A user links the personal Teams, Slack or Google account with the OAuth2 / OpenID Connect result of the provider.
 */
final readonly class LinkCollaborationIdentityCommand
{
    public function __construct(
        public string $tenantId,
        public string $userId,
        public PlatformType $platform,
        public string $code,
        public string $state,
    ) {}
}
