<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Queries;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator;
use Illuminate\Support\Str;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Models\ConversationThread;

/**
 * The threads of the inbox, newest activity first, filtered by status, channel (a channel type or a family: whatsapp, telegram, sms), operator
 * (all, unassigned, mine or one user), linked record and a search term over the phone number and the customer name.
 */
final class ListConversationThreadsQuery
{
    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, ConversationThread>
     */
    public function handle(array $filters, ?string $currentUserId, int $perPage = 25): LengthAwarePaginator
    {
        $query = ConversationThread::query()->with(['contact', 'assignedUser', 'latestMessage']);

        if (is_string($filters['status'] ?? null) && $filters['status'] !== '') {
            $query->where('status', $filters['status']);
        }

        $this->channel($query, $filters['channel_type'] ?? null);
        $this->assignee($query, $filters['assigned'] ?? null, $currentUserId);

        if (is_string($filters['linked_entity_type'] ?? null) && $filters['linked_entity_type'] !== '') {
            $query->where('linked_entity_type', $filters['linked_entity_type']);
        }

        if (is_string($filters['linked_entity_id'] ?? null) && $filters['linked_entity_id'] !== '') {
            $query->where('linked_entity_id', $filters['linked_entity_id']);
        }

        if (is_string($filters['contact_id'] ?? null) && $filters['contact_id'] !== '') {
            $query->where('contact_id', $filters['contact_id']);
        }

        $this->search($query, $filters['search'] ?? null);

        return $query->orderByDesc('last_message_at')->orderByDesc('created_at')->paginate(max(1, min(100, $perPage)));
    }

    /**
     * @param  Builder<ConversationThread>  $query
     */
    private function channel(Builder $query, mixed $channel): void
    {
        if (! is_string($channel) || $channel === '') {
            return;
        }

        $types = in_array($channel, ChannelType::values(), true)
            ? [$channel]
            : array_map(static fn (ChannelType $type): string => $type->value, array_filter(ChannelType::cases(), static fn (ChannelType $type): bool => $type->family() === $channel));

        $query->whereIn('preferred_channel', $types === [] ? ['-'] : $types);
    }

    /**
     * @param  Builder<ConversationThread>  $query
     */
    private function assignee(Builder $query, mixed $assigned, ?string $currentUserId): void
    {
        if (! is_string($assigned) || $assigned === '' || $assigned === 'all') {
            return;
        }

        match (true) {
            $assigned === 'unassigned' => $query->whereNull('assigned_user_id'),
            $assigned === 'mine' => $query->where('assigned_user_id', $currentUserId ?? '-'),
            Str::isUuid($assigned) => $query->where('assigned_user_id', $assigned),
            default => null,
        };
    }

    /**
     * @param  Builder<ConversationThread>  $query
     */
    private function search(Builder $query, mixed $term): void
    {
        if (! is_string($term) || trim($term) === '') {
            return;
        }

        $like = '%'.str_replace(['\\', '%', '_'], ['\\\\', '\\%', '\\_'], mb_strtolower(trim($term))).'%';

        $query->where(function ($inner) use ($like): void {
            $inner->whereRaw("LOWER(COALESCE(recipient_phone_e164, '')) LIKE ? ESCAPE '\\'", [$like])
                ->orWhereRaw("LOWER(COALESCE(recipient_telegram_chat_id, '')) LIKE ? ESCAPE '\\'", [$like])
                ->orWhereHas('contact', function ($contact) use ($like): void {
                    $contact->whereRaw("LOWER(COALESCE(company_name, '')) LIKE ? ESCAPE '\\'", [$like])
                        ->orWhereRaw("LOWER(COALESCE(first_name, '') || ' ' || COALESCE(last_name, '')) LIKE ? ESCAPE '\\'", [$like]);
                });
        });
    }
}
