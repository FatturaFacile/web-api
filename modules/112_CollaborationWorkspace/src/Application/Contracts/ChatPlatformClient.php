<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Contracts;

use Modules\CollaborationWorkspace\Application\Dto\ChatMessageRef;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

/**
 * What the module needs from a chat platform: write to a person, change a message already sent, answer in a conversation, check the connection.
 * The payload is the one the {@see CardRenderer} of the same platform produced.
 */
interface ChatPlatformClient
{
    public function platform(): PlatformType;

    /**
     * Opens (or reuses) the one to one conversation with the person and posts the payload into it.
     *
     * @param  array<string, mixed>  $payload
     *
     * @throws \Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException
     */
    public function sendDirect(CollaborationWorkspaceIntegration $integration, string $externalUserId, array $payload): ChatMessageRef;

    /**
     * Replaces the content of a message in place.
     *
     * @param  array<string, mixed>  $payload
     *
     * @throws \Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException
     */
    public function update(CollaborationWorkspaceIntegration $integration, string $channelId, string $messageId, array $payload): void;

    /**
     * Answers in a conversation the platform gave us (Slack: thread_ts; Teams: serviceUrl, reply_to_id).
     *
     * @param  array<string, mixed>  $payload
     * @param  array<string, string|null>  $context
     *
     * @throws \Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException
     */
    public function reply(CollaborationWorkspaceIntegration $integration, string $channelId, array $payload, array $context = []): void;

    /**
     * Whether the stored credentials still work.
     *
     * @return array{ok: bool, error: string|null}
     */
    public function health(CollaborationWorkspaceIntegration $integration): array;

    /**
     * The channels that can receive the alerts of the company.
     *
     * @return list<array{id: string, name: string}>
     */
    public function channels(CollaborationWorkspaceIntegration $integration): array;
}
