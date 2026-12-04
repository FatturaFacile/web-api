<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Modules\CollaborationWorkspace\Application\Commands\UnfurlErpEntityLinkInChatCommand;
use Modules\CollaborationWorkspace\Application\Services\ChatActorResolver;
use Modules\CollaborationWorkspace\Application\Services\ChatPlatforms;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Application\Services\EntityLinkParser;
use Modules\CollaborationWorkspace\Application\Services\EntityPreviewService;

/**
 * Turns the ERP links of a message into cards. The person who pasted the link is identified by the platform account; an unlinked person gets a "link your
 * account" card, a linked one gets the preview only when the permissions of the ERP let that user read the record, otherwise a localised "access denied"
 * card that carries nothing of the record (the same card an unknown record gets). Links that are not ERP records are left alone.
 */
final class UnfurlErpEntityLinkInChatHandler
{
    public function __construct(
        private readonly TenantContext $tenants,
        private readonly ChatActorResolver $actors,
        private readonly ChatPlatforms $platforms,
        private readonly EntityLinkParser $parser,
        private readonly EntityPreviewService $previews,
        private readonly CollaborationDictionary $dictionary,
    ) {}

    /**
     * @return array<string, array<string, mixed>> link => payload of the platform
     */
    public function handle(UnfurlErpEntityLinkInChatCommand $command): array
    {
        $references = [];

        foreach ($command->urls as $url) {
            $reference = $this->parser->parse($url);

            if ($reference !== null) {
                $references[$url] = $reference;
            }
        }

        if ($references === []) {
            return [];
        }

        $tenant = $this->actors->tenantFor($command->platform, $command->externalWorkspaceId, $command->externalUserId);

        if ($tenant === null) {
            return [];
        }

        return (array) $this->tenants->runWithTenant($tenant, function () use ($command, $references, $tenant): array {
            $renderer = $this->platforms->renderer($command->platform);
            $actor = $this->actors->actor($command->platform, $command->externalUserId, (string) $tenant->id);
            $locale = $actor !== null && in_array((string) $actor['user']->locale, ['it', 'de', 'fr', 'en'], true) ? (string) $actor['user']->locale : (string) config('app.locale', 'it');
            $text = fn (string $key): string => $this->dictionary->text($locale, 'COLLAB_WS.UNFURL.'.$key);
            $cards = [];

            foreach ($references as $url => $reference) {
                if ($actor === null) {
                    $cards[$url] = $renderer->notice($text('LOGIN_TITLE'), $text('LOGIN_BODY'), $text('BTN.LINK_ACCOUNT'), rtrim((string) config('app.frontend_url'), '/').'/integrations/collaboration');

                    continue;
                }

                $preview = $this->previews->preview($actor['user'], (string) $tenant->id, $reference, $locale);
                $cards[$url] = $preview !== null ? $renderer->preview($preview) : $renderer->notice($text('DENIED_TITLE'), $text('DENIED_BODY'));
            }

            return $cards;
        });
    }
}
