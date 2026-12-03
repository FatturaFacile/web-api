<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Queries;

use Modules\CollaborationWorkspace\Application\Exceptions\CollaborationException;
use Modules\CollaborationWorkspace\Application\Services\ChatPlatforms;
use Modules\CollaborationWorkspace\Application\Services\OAuthStateStore;
use Modules\CollaborationWorkspace\Domain\Enums\OAuthPurpose;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * The provider URL the browser is sent to for the consent, with a fresh anti CSRF state bound to the company, the user, the platform and the purpose.
 */
final class BuildOAuthAuthorizeUrlQuery
{
    public function __construct(
        private readonly ChatPlatforms $platforms,
        private readonly OAuthStateStore $states,
    ) {}

    /**
     * @return array{authorize_url: string, state: string, redirect_uri: string}
     */
    public function handle(string $tenantId, string $userId, PlatformType $platform, OAuthPurpose $purpose): array
    {
        if (! $this->configured($platform)) {
            throw CollaborationException::because('platform_not_configured', 'COLLAB_WS.ERR.PLATFORM_NOT_CONFIGURED', 409);
        }

        $redirectUri = (string) config('collaboration_workspace.oauth.redirect_uri');
        $issued = $this->states->issue($tenantId, $userId, $platform, $purpose);

        return [
            'authorize_url' => $this->platforms->oauth($platform)->authorizeUrl($purpose, $issued['state'], $issued['nonce'], $redirectUri),
            'state' => $issued['state'],
            'redirect_uri' => $redirectUri,
        ];
    }

    private function configured(PlatformType $platform): bool
    {
        $key = match ($platform) {
            PlatformType::MicrosoftTeamsEntraGraph => 'teams',
            PlatformType::SlackApp => 'slack',
            PlatformType::GoogleWorkspace => 'google',
        };

        return (string) config("collaboration_workspace.{$key}.client_id", '') !== '';
    }
}
