<?php

declare(strict_types=1);

namespace App\Events\Auth;

use App\Models\User;

/**
 * A Bearer token was rotated by the refresh endpoint: the old token no longer works and the new one continues the same access.
 */
final readonly class AccessTokenRefreshed
{
    public function __construct(
        public User $user,
        public string $oldTokenId,
        public string $newTokenId,
    ) {}
}
