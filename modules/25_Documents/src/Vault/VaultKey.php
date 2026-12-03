<?php

declare(strict_types=1);

namespace Modules\Documents\Vault;

/**
 * Master key of the vault: 32 bytes derived from `dms.vault.master_key`, or from the application key when it is empty.
 * Losing it makes every stored file unreadable, so production sets its own key and keeps it with the backups.
 */
final class VaultKey
{
    public static function master(): string
    {
        $key = (string) (config('dms.vault.master_key') ?: config('app.key'));

        if (str_starts_with($key, 'base64:')) {
            $key = (string) base64_decode(substr($key, 7), true);
        }

        return hash('sha256', $key, true);
    }
}
