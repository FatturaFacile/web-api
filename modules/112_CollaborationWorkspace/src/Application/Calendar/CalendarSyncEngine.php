<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Calendar;

use App\Models\User;
use Carbon\CarbonImmutable;
use LogicException;
use Modules\CollaborationWorkspace\Application\Contracts\CalendarProviderClient;
use Modules\CollaborationWorkspace\Application\Dto\CalendarDelta;
use Modules\CollaborationWorkspace\Application\Dto\ErpCalendarItem;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Application\Services\CalendarTokenManager;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use Modules\CollaborationWorkspace\Domain\Enums\ErpEntityType;
use Modules\CollaborationWorkspace\Domain\Privacy\CalendarEventPrivacyMasker;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;
use Modules\CollaborationWorkspace\Models\CalendarSyncedEventMapping;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;
use Throwable;

/**
 * The bidirectional delta synchronisation of one calendar binding.
 *
 * Pull (bidirectional only): the provider delta since the stored token (Graph deltaLink, Google syncToken; an expired token restarts from a full listing).
 * An event we wrote that comes back with the hash we stored is our own echo and is ignored, which is what stops the sync from looping. A real edit of a CRM
 * meeting is applied to the ERP; an edit of anything the ERP owns (visits, absences, deadlines) is put back by the push; an event the user deleted is
 * remembered (tombstone) and not recreated until the ERP record itself changes.
 *
 * Push: every enabled record kind of the window is created or updated when its content hash changed; events whose record vanished from the ERP (cancelled
 * meeting, withdrawn leave) are removed, and so are the events of a kind the user switched off. Absences only ever leave as the masked "Out of Office"
 * block, checked again here before anything is written (GDPR Art. 9, Swiss nLPD).
 */
final class CalendarSyncEngine
{
    private const string Tombstone = 'deleted:';

    private const string Dirty = 'dirty';

    public function __construct(
        private readonly CalendarRegistry $registry,
        private readonly CalendarTokenManager $tokens,
        private readonly CollaborationDictionary $dictionary,
        private readonly CalendarEventPrivacyMasker $masker,
    ) {}

    /**
     * Must run inside the tenant context of the company of the binding.
     *
     * @return array{pushed: int, removed: int, pulled: int, echoes: int, failed: int, error: string|null}
     */
    public function sync(CalendarSyncBinding $binding): array
    {
        $report = ['pushed' => 0, 'removed' => 0, 'pulled' => 0, 'echoes' => 0, 'failed' => 0, 'error' => null];

        try {
            $user = User::query()->findOrFail($binding->user_id);
            $identity = CollaborationUserIdentity::query()
                ->where('user_id', $binding->user_id)->where('platform_type', $binding->provider->platform()->value)->whereNotNull('verified_at')->first();

            if ($identity === null) {
                throw new ChatPlatformException('The calendar account is not linked.');
            }

            $client = $this->registry->client($binding->provider);
            $token = $this->tokens->accessToken($identity);
            $locale = in_array((string) $user->locale, ['it', 'de', 'fr', 'en'], true) ? (string) $user->locale : 'it';
            $from = CarbonImmutable::now()->subDays((int) config('collaboration_workspace.calendar.days_back', 7))->startOfDay();
            $to = CarbonImmutable::now()->addDays((int) config('collaboration_workspace.calendar.days_forward', 120))->endOfDay();

            $nextToken = $binding->delta_sync_token;

            if ($binding->sync_direction->readsFromCalendar()) {
                $delta = $client->delta($token, $binding->external_calendar_id, $binding->delta_sync_token, $from, $to);

                if ($delta->resetRequired) {
                    $delta = $client->delta($token, $binding->external_calendar_id, null, $from, $to);
                }

                $this->pull($binding, $user, $delta, $report);
                $nextToken = $delta->nextToken ?? $nextToken;
            }

            $this->push($binding, $user, $client, $token, $locale, $from, $to, $report);

            $binding->forceFill([
                'delta_sync_token' => $binding->sync_direction->readsFromCalendar() ? $nextToken : null,
                'last_synced_at' => now(),
                'last_sync_error' => $report['error'],
            ])->save();
        } catch (Throwable $exception) {
            $report['error'] = $exception instanceof ChatPlatformException ? $exception->getMessage() : 'Calendar sync failed.';

            if (! $exception instanceof ChatPlatformException) {
                report($exception);
            }

            $binding->forceFill(['last_sync_error' => mb_substr($report['error'], 0, 500)])->save();
        }

        return $report;
    }

    /**
     * @param  array{pushed: int, removed: int, pulled: int, echoes: int, failed: int, error: string|null}  $report
     */
    private function pull(CalendarSyncBinding $binding, User $user, CalendarDelta $delta, array &$report): void
    {
        foreach ($delta->changed as $event) {
            $mapping = CalendarSyncedEventMapping::query()->where('binding_id', $binding->id)->where('external_event_id', $event->id)->first();

            if ($mapping === null) {
                continue;
            }

            $content = $event->toContent();

            // The echo of our own write: same content as the one we published.
            if ($content->hash() === $mapping->last_synced_hash) {
                $report['echoes']++;

                if ($event->etag !== null && $event->etag !== $mapping->external_etag) {
                    $mapping->forceFill(['external_etag' => $event->etag])->save();
                }

                continue;
            }

            $applied = $this->registry->source($mapping->erp_entity_type)->applyExternalChange($mapping->erp_entity_id, $user, $content);

            $mapping->forceFill([
                'last_synced_hash' => $applied ? $content->hash() : self::Dirty,
                'external_etag' => $event->etag,
                'event_ends_at' => $applied ? $content->end : $mapping->event_ends_at,
            ])->save();

            if ($applied) {
                $report['pulled']++;
            }
        }

        foreach ($delta->deletedIds as $externalId) {
            $mapping = CalendarSyncedEventMapping::query()->where('binding_id', $binding->id)->where('external_event_id', $externalId)->first();

            if ($mapping !== null && ! str_starts_with($mapping->last_synced_hash, self::Tombstone)) {
                $mapping->forceFill(['last_synced_hash' => self::Tombstone.($mapping->last_synced_hash === self::Dirty ? '' : $mapping->last_synced_hash)])->save();
            }
        }
    }

    /**
     * @param  array{pushed: int, removed: int, pulled: int, echoes: int, failed: int, error: string|null}  $report
     */
    private function push(CalendarSyncBinding $binding, User $user, CalendarProviderClient $client, string $token, string $locale, CarbonImmutable $from, CarbonImmutable $to, array &$report): void
    {
        $enabled = $binding->enabledTypes();
        $title = $this->dictionary->text($locale, 'COLLAB_WS.CALENDAR.OUT_OF_OFFICE');

        foreach ($enabled as $type) {
            $items = $this->registry->source($type)->items($user, $from, $to, $locale);
            $seen = [];

            foreach ($items as $item) {
                $seen[$item->entityId] = true;

                if ($type->isPersonalAbsence() && ! $this->masker->isMasked($item->content, $title)) {
                    throw new LogicException('An absence must be published as the masked out of office block only.');
                }

                try {
                    $this->pushItem($binding, $client, $token, $type, $item, $report);
                } catch (ChatPlatformException $exception) {
                    $report['failed']++;
                    $report['error'] ??= $exception->getMessage();
                }
            }

            // Records that vanished from the ERP while their event is still inside the window (cancelled meeting, withdrawn leave).
            $gone = CalendarSyncedEventMapping::query()->where('binding_id', $binding->id)->where('erp_entity_type', $type->value)
                ->where(fn ($query) => $query->whereNull('event_ends_at')->orWhere('event_ends_at', '>=', $from))->get()
                ->reject(fn (CalendarSyncedEventMapping $mapping): bool => isset($seen[$mapping->erp_entity_id]));

            foreach ($gone as $mapping) {
                $this->removeMapping($binding, $client, $token, $mapping, $report);
            }
        }

        // Kinds the user switched off: their events leave the calendar.
        $disabled = array_map(static fn (ErpEntityType $type): string => $type->value, array_filter(ErpEntityType::cases(), static fn (ErpEntityType $type): bool => ! in_array($type, $enabled, true)));

        if ($disabled !== []) {
            foreach (CalendarSyncedEventMapping::query()->where('binding_id', $binding->id)->whereIn('erp_entity_type', $disabled)->get() as $mapping) {
                $this->removeMapping($binding, $client, $token, $mapping, $report);
            }
        }
    }

    /**
     * @param  array{pushed: int, removed: int, pulled: int, echoes: int, failed: int, error: string|null}  $report
     */
    private function pushItem(CalendarSyncBinding $binding, CalendarProviderClient $client, string $token, ErpEntityType $type, ErpCalendarItem $item, array &$report): void
    {
        $hash = $item->content->hash();
        $mapping = CalendarSyncedEventMapping::query()->where('binding_id', $binding->id)->where('erp_entity_type', $type->value)->where('erp_entity_id', $item->entityId)->first();

        if ($mapping === null) {
            $this->create($binding, $client, $token, $type, $item, null);
            $report['pushed']++;

            return;
        }

        if (str_starts_with($mapping->last_synced_hash, self::Tombstone)) {
            // The user deleted the event: it stays deleted until the ERP record changes.
            if (substr($mapping->last_synced_hash, strlen(self::Tombstone)) === $hash) {
                return;
            }

            $this->create($binding, $client, $token, $type, $item, $mapping);
            $report['pushed']++;

            return;
        }

        if ($mapping->last_synced_hash === $hash) {
            return;
        }

        try {
            $ref = $client->update($token, $binding->external_calendar_id, $mapping->external_event_id, $item->content);
        } catch (ChatPlatformException) {
            // The event is gone from the calendar and the delta did not tell yet: write it again.
            $this->create($binding, $client, $token, $type, $item, $mapping);
            $report['pushed']++;

            return;
        }

        $mapping->forceFill(['external_etag' => $ref->etag, 'last_synced_hash' => $hash, 'event_ends_at' => $item->content->end])->save();
        $report['pushed']++;
    }

    private function create(CalendarSyncBinding $binding, CalendarProviderClient $client, string $token, ErpEntityType $type, ErpCalendarItem $item, ?CalendarSyncedEventMapping $mapping): void
    {
        $ref = $client->create($token, $binding->external_calendar_id, $item->content, $type->value.':'.$item->entityId);

        $mapping ??= new CalendarSyncedEventMapping;
        $mapping->fill([
            'tenant_id' => $binding->tenant_id,
            'binding_id' => $binding->id,
            'erp_entity_type' => $type,
            'erp_entity_id' => $item->entityId,
            'external_event_id' => $ref->id,
            'external_etag' => $ref->etag,
            'last_synced_hash' => $item->content->hash(),
            'event_ends_at' => $item->content->end,
        ])->save();
    }

    /**
     * @param  array{pushed: int, removed: int, pulled: int, echoes: int, failed: int, error: string|null}  $report
     */
    private function removeMapping(CalendarSyncBinding $binding, CalendarProviderClient $client, string $token, CalendarSyncedEventMapping $mapping, array &$report): void
    {
        try {
            if (! str_starts_with($mapping->last_synced_hash, self::Tombstone)) {
                $client->delete($token, $binding->external_calendar_id, $mapping->external_event_id);
            }

            $mapping->delete();
            $report['removed']++;
        } catch (ChatPlatformException $exception) {
            $report['failed']++;
            $report['error'] ??= $exception->getMessage();
        }
    }
}
