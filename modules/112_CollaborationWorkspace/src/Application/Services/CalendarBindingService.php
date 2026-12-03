<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use Modules\CollaborationWorkspace\Application\Calendar\CalendarRegistry;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Application\Exceptions\CollaborationException;
use Modules\CollaborationWorkspace\Domain\Enums\CalendarProvider;
use Modules\CollaborationWorkspace\Domain\Enums\SyncDirection;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;

/**
 * The calendar bindings a user manages: which of their calendars receives which ERP records. A binding needs the linked account of the provider, and the
 * calendar must be one the provider lists for that account, so a binding can never point at somebody else's calendar.
 */
final class CalendarBindingService
{
    public function __construct(
        private readonly CalendarRegistry $registry,
        private readonly CalendarTokenManager $tokens,
    ) {}

    /**
     * The calendars the user can bind on the provider.
     *
     * @return list<array{id: string, name: string}>
     */
    public function calendars(string $userId, CalendarProvider $provider): array
    {
        $identity = $this->identity($userId, $provider);

        try {
            return $this->registry->client($provider)->calendars($this->tokens->accessToken($identity));
        } catch (ChatPlatformException $exception) {
            report($exception);

            throw CollaborationException::because('calendar_unreachable', 'COLLAB_WS.ERR.CALENDAR_UNREACHABLE', 502);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(string $tenantId, string $userId, array $data): CalendarSyncBinding
    {
        $provider = CalendarProvider::from((string) $data['provider']);
        $known = collect($this->calendars($userId, $provider))->firstWhere('id', (string) $data['external_calendar_id']);

        if ($known === null) {
            throw CollaborationException::because('calendar_not_found', 'COLLAB_WS.ERR.CALENDAR_NOT_FOUND', 422);
        }

        $binding = new CalendarSyncBinding;
        $binding->fill([
            'tenant_id' => $tenantId,
            'user_id' => $userId,
            'provider' => $provider,
            'external_calendar_id' => (string) $data['external_calendar_id'],
            'external_calendar_name' => (string) ($data['external_calendar_name'] ?? $known['name']),
            'sync_direction' => SyncDirection::from((string) ($data['sync_direction'] ?? SyncDirection::BiDirectional->value)),
            'sync_crm_meetings' => (bool) ($data['sync_crm_meetings'] ?? true),
            'sync_field_service_visits' => (bool) ($data['sync_field_service_visits'] ?? true),
            'sync_approved_leaves' => (bool) ($data['sync_approved_leaves'] ?? false),
            'sync_tax_deadlines' => (bool) ($data['sync_tax_deadlines'] ?? false),
        ])->save();

        return $binding;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(CalendarSyncBinding $binding, array $data): CalendarSyncBinding
    {
        $fields = array_intersect_key($data, array_flip(['sync_direction', 'sync_crm_meetings', 'sync_field_service_visits', 'sync_approved_leaves', 'sync_tax_deadlines']));

        if (isset($fields['sync_direction'])) {
            $fields['sync_direction'] = SyncDirection::from((string) $fields['sync_direction']);
        }

        // A binding that stops reading the calendar forgets the token: a later switch back starts from a full listing.
        if (isset($fields['sync_direction']) && $fields['sync_direction'] === SyncDirection::ErpToCalendarOnly) {
            $fields['delta_sync_token'] = null;
        }

        $binding->fill($fields)->save();

        return $binding;
    }

    public function delete(CalendarSyncBinding $binding): void
    {
        $binding->delete();
    }

    private function identity(string $userId, CalendarProvider $provider): CollaborationUserIdentity
    {
        $identity = CollaborationUserIdentity::query()->where('user_id', $userId)->where('platform_type', $provider->platform()->value)->whereNotNull('verified_at')->first();

        if ($identity === null) {
            throw CollaborationException::because('calendar_not_linked', 'COLLAB_WS.ERR.CALENDAR_NOT_LINKED', 409);
        }

        return $identity;
    }
}
