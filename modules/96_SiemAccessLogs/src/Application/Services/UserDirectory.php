<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Services;

use App\Models\User;

/**
 * Name and e-mail of the users that appear in a page of sessions or log records, loaded in one query.
 */
final class UserDirectory
{
    /**
     * @param  iterable<string|null>  $userIds
     * @return array<string, array{id: string, name: string|null, email: string|null}>
     */
    public function lookup(iterable $userIds): array
    {
        $ids = collect($userIds)->filter()->unique()->values()->all();

        if ($ids === []) {
            return [];
        }

        return User::query()->whereIn('id', $ids)->get(['id', 'name', 'email'])
            ->mapWithKeys(fn (User $user): array => [(string) $user->getKey() => ['id' => (string) $user->getKey(), 'name' => $user->name, 'email' => $user->email]])
            ->all();
    }
}
