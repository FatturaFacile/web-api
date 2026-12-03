<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use Illuminate\Contracts\Container\Container;
use InvalidArgumentException;
use Modules\CollaborationWorkspace\Application\Contracts\CardRenderer;
use Modules\CollaborationWorkspace\Application\Contracts\ChatPlatformClient;
use Modules\CollaborationWorkspace\Application\Contracts\OAuthProvider;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Infrastructure\OAuth\GoogleOAuthProvider;
use Modules\CollaborationWorkspace\Infrastructure\OAuth\MicrosoftOAuthProvider;
use Modules\CollaborationWorkspace\Infrastructure\OAuth\SlackOAuthProvider;
use Modules\CollaborationWorkspace\Infrastructure\Slack\BlockKitRenderer;
use Modules\CollaborationWorkspace\Infrastructure\Slack\SlackChatClient;
use Modules\CollaborationWorkspace\Infrastructure\Teams\AdaptiveCardRenderer;
use Modules\CollaborationWorkspace\Infrastructure\Teams\TeamsChatClient;

/**
 * The platform specific collaborators (chat client, card renderer, OAuth flow) of a {@see PlatformType}, resolved from the container so a deployment or a test
 * can replace any of them.
 */
final class ChatPlatforms
{
    public function __construct(private readonly Container $container) {}

    public function client(PlatformType $platform): ChatPlatformClient
    {
        /** @var ChatPlatformClient */
        return $this->container->make(match ($platform) {
            PlatformType::MicrosoftTeamsEntraGraph => TeamsChatClient::class,
            PlatformType::SlackApp => SlackChatClient::class,
            PlatformType::GoogleWorkspace => throw new InvalidArgumentException('Google Workspace has no chat.'),
        });
    }

    public function renderer(PlatformType $platform): CardRenderer
    {
        /** @var CardRenderer */
        return $this->container->make(match ($platform) {
            PlatformType::MicrosoftTeamsEntraGraph => AdaptiveCardRenderer::class,
            PlatformType::SlackApp => BlockKitRenderer::class,
            PlatformType::GoogleWorkspace => throw new InvalidArgumentException('Google Workspace has no cards.'),
        });
    }

    public function oauth(PlatformType $platform): OAuthProvider
    {
        /** @var OAuthProvider */
        return $this->container->make(match ($platform) {
            PlatformType::MicrosoftTeamsEntraGraph => MicrosoftOAuthProvider::class,
            PlatformType::SlackApp => SlackOAuthProvider::class,
            PlatformType::GoogleWorkspace => GoogleOAuthProvider::class,
        });
    }
}
