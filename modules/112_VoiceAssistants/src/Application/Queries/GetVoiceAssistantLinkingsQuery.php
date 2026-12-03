<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * Paginated linkings of voice surfaces, filterable by platform, user, active state and locale. Without the admin flag only the own linkings are listed.
 */
final class GetVoiceAssistantLinkingsQuery
{
    /**
     * @param  array<string, mixed>  $filters  platform, user_id, is_active, locale
     * @return LengthAwarePaginator<int, VoiceAssistantAccountLinking>
     */
    public function handle(array $filters, int $perPage, string $actorId, bool $all): LengthAwarePaginator
    {
        return VoiceAssistantAccountLinking::query()
            ->with('user:id,name,email')
            ->when(! $all, static fn ($query) => $query->where('user_id', $actorId))
            ->when($all && ! empty($filters['user_id']), static fn ($query) => $query->where('user_id', (string) $filters['user_id']))
            ->when(! empty($filters['platform']), static fn ($query) => $query->where('voice_platform', (string) $filters['platform']))
            ->when(! empty($filters['locale']), static fn ($query) => $query->where('locale', (string) $filters['locale']))
            ->when(isset($filters['is_active']) && $filters['is_active'] !== '', static fn ($query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->orderByDesc('last_used_at')
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }
}
