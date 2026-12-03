<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\VoiceAssistants\Models\VoiceCommandExecutionLog;

/**
 * Paginated execution log of the voice commands, filterable by platform, intent, user, status (success, blocked_pin_required, failed), date range and
 * a text search over the utterance. Without the admin flag only the commands of the actor are listed.
 */
final class GetVoiceCommandExecutionLogsQuery
{
    /**
     * @param  array<string, mixed>  $filters  platform, intent, user_id, status, date_from, date_to, search
     * @return LengthAwarePaginator<int, VoiceCommandExecutionLog>
     */
    public function handle(array $filters, int $perPage, string $actorId, bool $all): LengthAwarePaginator
    {
        return VoiceCommandExecutionLog::query()
            ->with('user:id,name,email')
            ->when(! $all, static fn (Builder $query) => $query->where('user_id', $actorId))
            ->when($all && ! empty($filters['user_id']), static fn (Builder $query) => $query->where('user_id', (string) $filters['user_id']))
            ->when(! empty($filters['platform']), static fn (Builder $query) => $query->where('voice_platform', (string) $filters['platform']))
            ->when(! empty($filters['intent']), static fn (Builder $query) => $query->where('resolved_intent_name', (string) $filters['intent']))
            ->when(! empty($filters['date_from']), static fn (Builder $query) => $query->where('created_at', '>=', (string) $filters['date_from'].' 00:00:00'))
            ->when(! empty($filters['date_to']), static fn (Builder $query) => $query->where('created_at', '<=', (string) $filters['date_to'].' 23:59:59'))
            ->when(! empty($filters['search']), static fn (Builder $query) => $query->whereRaw('LOWER(transcribed_utterance) LIKE ?', ['%'.mb_strtolower(str_replace(['%', '_'], '', (string) $filters['search'])).'%']))
            ->when(! empty($filters['status']), fn (Builder $query) => $this->status($query, (string) $filters['status']))
            ->orderByDesc('created_at')
            ->orderByDesc('id')
            ->paginate($perPage);
    }

    /**
     * @param  Builder<VoiceCommandExecutionLog>  $query
     * @return Builder<VoiceCommandExecutionLog>
     */
    private function status(Builder $query, string $status): Builder
    {
        return match ($status) {
            'success' => $query->where('success', true),
            'blocked_pin_required' => $query->where('success', false)->where('requires_pin_verification', true)->where('pin_verified', false),
            'failed' => $query->where('success', false)->where(static function (Builder $inner): void {
                $inner->where('requires_pin_verification', false)->orWhere('pin_verified', true);
            }),
            default => $query,
        };
    }
}
