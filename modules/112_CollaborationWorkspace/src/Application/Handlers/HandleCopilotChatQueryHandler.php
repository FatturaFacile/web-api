<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Log;
use Modules\CollaborationWorkspace\Application\Commands\HandleCopilotChatQueryCommand;
use Modules\CollaborationWorkspace\Application\Contracts\CopilotGateway;
use Modules\CollaborationWorkspace\Application\Dto\CopilotAnswer;
use Modules\CollaborationWorkspace\Application\Services\ChatActorResolver;
use Modules\CollaborationWorkspace\Application\Services\ChatPlatforms;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;
use Throwable;

/**
 * Answers a chat question with the ERP Copilot (Mod 095), as the ERP user mapped to the sender and inside the company of the workspace. An unlinked sender is
 * asked to link the account and nothing is forwarded; the question never runs with more rights than that user has in the web app.
 */
final class HandleCopilotChatQueryHandler
{
    public function __construct(
        private readonly TenantContext $tenants,
        private readonly ChatActorResolver $actors,
        private readonly ChatPlatforms $platforms,
        private readonly CopilotGateway $copilot,
        private readonly CollaborationDictionary $dictionary,
    ) {}

    /**
     * @return bool whether an answer was posted
     */
    public function handle(HandleCopilotChatQueryCommand $command): bool
    {
        $tenant = $this->actors->tenantFor($command->platform, $command->externalWorkspaceId, $command->externalUserId);

        if ($tenant === null) {
            return false;
        }

        return (bool) $this->tenants->runWithTenant($tenant, function () use ($command, $tenant): bool {
            $integration = CollaborationWorkspaceIntegration::query()->where('platform_type', $command->platform->value)->where('is_active', true)->first();

            if ($integration === null) {
                return false;
            }

            $renderer = $this->platforms->renderer($command->platform);
            $actor = $this->actors->actor($command->platform, $command->externalUserId, (string) $tenant->id);
            $locale = $actor !== null && in_array((string) $actor['user']->locale, ['it', 'de', 'fr', 'en'], true) ? (string) $actor['user']->locale : (string) config('app.locale', 'it');
            $text = fn (string $key): string => $this->dictionary->text($locale, 'COLLAB_WS.COPILOT.'.$key);
            $frontend = rtrim((string) config('app.frontend_url'), '/');

            if ($actor === null) {
                $payload = $renderer->notice($text('TITLE'), $text('LOGIN_REQUIRED'), $text('BTN.LINK_ACCOUNT'), $frontend.'/integrations/collaboration');
            } else {
                $prompt = $this->cleanPrompt($command->text);

                if ($prompt === '') {
                    $payload = $renderer->notice($text('TITLE'), $text('EMPTY_PROMPT'));
                } else {
                    $answer = $this->copilot->ask($actor['user'], (string) $tenant->id, $prompt, $locale);
                    $payload = $answer->ok
                        ? $renderer->copilot($answer, ['title' => $text('TITLE'), 'footer' => $text('FOOTER')])
                        : $renderer->notice($text('TITLE'), $text('UNAVAILABLE'), $text('BTN.OPEN_ERP'), $frontend.'/copilot');
                }
            }

            try {
                $this->platforms->client($command->platform)->reply($integration, $command->channelId, $payload, $command->replyContext);

                return true;
            } catch (Throwable $exception) {
                Log::warning('Copilot answer could not be posted.', ['platform' => $command->platform->value, 'error' => $exception->getMessage()]);

                return false;
            }
        });
    }

    /**
     * The question without the mention of the bot (Slack <@U123>, Teams <at>FatturaFacile</at>) and surplus blanks.
     */
    public function cleanPrompt(string $text): string
    {
        $text = (string) preg_replace(['/<@[A-Z0-9]+(\|[^>]*)?>/', '/<at>.*?<\/at>/i', '/&nbsp;/'], ' ', $text);

        return trim((string) preg_replace('/\s+/u', ' ', $text));
    }
}
