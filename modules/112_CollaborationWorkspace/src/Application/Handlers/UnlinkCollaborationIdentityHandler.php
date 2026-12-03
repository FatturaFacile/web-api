<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\CollaborationWorkspace\Application\Commands\UnlinkCollaborationIdentityCommand;
use Modules\CollaborationWorkspace\Models\CalendarSyncBinding;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;

/**
 * Removes the link of a user with an external account, with the delegated tokens and the calendar bindings that were reached with them.
 */
final class UnlinkCollaborationIdentityHandler
{
    public function handle(UnlinkCollaborationIdentityCommand $command): bool
    {
        return DB::transaction(function () use ($command): bool {
            $identities = CollaborationUserIdentity::query()->where('user_id', $command->userId)->where('platform_type', $command->platform->value)->get();

            foreach ($identities as $identity) {
                $identity->forceFill(['encrypted_oauth_tokens_json' => null])->save();
                $identity->delete();
            }

            $provider = $command->platform->calendarProvider();

            if ($provider !== null) {
                CalendarSyncBinding::query()->where('user_id', $command->userId)->where('provider', $provider->value)->each(fn (CalendarSyncBinding $binding): ?bool => $binding->delete());
            }

            return $identities->isNotEmpty();
        });
    }
}
