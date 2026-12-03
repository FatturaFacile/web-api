<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Dto;

/**
 * What the authorisation code of an OAuth2 / OpenID Connect sign-in turned into, once the provider (and the signature of its id_token) vouched for it.
 */
final readonly class OAuthResult
{
    /**
     * @param  array<string, mixed>  $workspaceTokens  secrets of the workspace connection (bot token, service URL), stored encrypted
     * @param  array<string, mixed>  $userTokens  delegated tokens of the person (access, refresh, expiry), stored encrypted
     */
    public function __construct(
        public string $workspaceId,
        public ?string $workspaceName,
        public ?string $botUserId,
        public ?string $externalUserId,
        public ?string $externalEmail,
        public array $workspaceTokens = [],
        public array $userTokens = [],
    ) {}
}
