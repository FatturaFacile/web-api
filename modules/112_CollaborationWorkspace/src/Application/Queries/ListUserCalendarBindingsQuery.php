<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Queries;

use Illuminate\Database\Eloquent\Collection;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;

/**
 * The calendar bindings of one user of the company.
 */
final class ListUserCalendarBindingsQuery
{
    /**
     * @return Collection<int, CalendarSyncBinding>
     */
    public function handle(string $userId): Collection
    {
        return CalendarSyncBinding::query()->where('user_id', $userId)->orderBy('created_at')->get();
    }
}
