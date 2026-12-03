<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Jobs;

use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\CollaborationWorkspace\Application\Commands\HandleCopilotChatQueryCommand;
use Modules\CollaborationWorkspace\Application\Commands\UnfurlErpEntityLinkInChatCommand;
use Modules\CollaborationWorkspace\Application\Handlers\HandleCopilotChatQueryHandler;
use Modules\CollaborationWorkspace\Application\Handlers\UnfurlErpEntityLinkInChatHandler;
use Modules\CollaborationWorkspace\Application\Services\ChatActorResolver;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Infrastructure\Slack\SlackChatClient;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

/**
 * The slow work behind a chat event the platform wants acknowledged within seconds: a Copilot question (Slack mention or direct message, Teams message) and
 * the preview of the links a Slack message shared. The event was authenticated before it was queued.
 */
final class ProcessChatEventJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public const string SlackCopilot = 'slack_copilot';

    public const string TeamsCopilot = 'teams_copilot';

    public const string SlackLinkShared = 'slack_link_shared';

    public int $tries = 2;

    /**
     * @param  array<string, mixed>  $data
     */
    public function __construct(
        public readonly string $kind,
        public readonly array $data,
    ) {}

    public function handle(HandleCopilotChatQueryHandler $copilot, UnfurlErpEntityLinkInChatHandler $unfurl, ChatActorResolver $actors, TenantContext $tenants, SlackChatClient $slack): void
    {
        match ($this->kind) {
            self::SlackCopilot => $copilot->handle(new HandleCopilotChatQueryCommand(
                PlatformType::SlackApp, (string) $this->data['workspace_id'], (string) $this->data['user_id'], (string) $this->data['text'], (string) $this->data['channel'],
                ['thread_ts' => isset($this->data['thread_ts']) ? (string) $this->data['thread_ts'] : null],
            )),
            self::TeamsCopilot => $copilot->handle(new HandleCopilotChatQueryCommand(
                PlatformType::MicrosoftTeamsEntraGraph, (string) $this->data['workspace_id'], (string) $this->data['user_id'], (string) $this->data['text'], (string) $this->data['channel'],
                ['service_url' => (string) $this->data['service_url'], 'reply_to_id' => isset($this->data['reply_to_id']) ? (string) $this->data['reply_to_id'] : null],
            )),
            self::SlackLinkShared => $this->unfurlSlackLinks($unfurl, $actors, $tenants, $slack),
            default => null,
        };
    }

    private function unfurlSlackLinks(UnfurlErpEntityLinkInChatHandler $unfurl, ChatActorResolver $actors, TenantContext $tenants, SlackChatClient $slack): void
    {
        $workspace = (string) $this->data['workspace_id'];
        $cards = $unfurl->handle(new UnfurlErpEntityLinkInChatCommand(PlatformType::SlackApp, $workspace, (string) $this->data['user_id'], array_values((array) $this->data['urls'])));

        if ($cards === []) {
            return;
        }

        $tenant = $actors->tenantFor(PlatformType::SlackApp, $workspace, (string) $this->data['user_id']);

        if ($tenant === null) {
            return;
        }

        $tenants->runWithTenant($tenant, function () use ($cards, $slack): void {
            $integration = CollaborationWorkspaceIntegration::query()->where('platform_type', PlatformType::SlackApp->value)->where('is_active', true)->first();

            if ($integration === null) {
                return;
            }

            $unfurls = [];

            foreach ($cards as $url => $payload) {
                $unfurls[$url] = ['blocks' => $payload['blocks'] ?? []];
            }

            $slack->unfurl($integration, (string) $this->data['channel'], (string) $this->data['message_ts'], $unfurls);
        });
    }
}
