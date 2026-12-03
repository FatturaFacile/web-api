<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Queries;

use Illuminate\Database\Eloquent\Collection;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

/**
 * The status of the collaboration integration for one user of the company: the workspaces the company connected, which platforms the platform operator
 * configured at all (so the screen can say "not available"), the accounts the user linked and the calendars the user binds.
 */
final class GetCollaborationIntegrationStatusQuery
{
    /**
     * @return array{integrations: Collection<int, CollaborationWorkspaceIntegration>, identities: Collection<int, CollaborationUserIdentity>, calendar_bindings: Collection<int, CalendarSyncBinding>, platforms: array<string, array{configured: bool}>}
     */
    public function handle(string $userId): array
    {
        $platforms = [];

        foreach (PlatformType::cases() as $platform) {
            $key = match ($platform) {
                PlatformType::MicrosoftTeamsEntraGraph => 'teams',
                PlatformType::SlackApp => 'slack',
                PlatformType::GoogleWorkspace => 'google',
            };
            $platforms[$platform->value] = ['configured' => (string) config("collaboration_workspace.{$key}.client_id", '') !== ''];
        }

        return [
            'integrations' => CollaborationWorkspaceIntegration::query()->orderBy('platform_type')->get(),
            'identities' => CollaborationUserIdentity::query()->where('user_id', $userId)->get(),
            'calendar_bindings' => CalendarSyncBinding::query()->where('user_id', $userId)->orderBy('created_at')->get(),
            'platforms' => $platforms,
        ];
    }
}
