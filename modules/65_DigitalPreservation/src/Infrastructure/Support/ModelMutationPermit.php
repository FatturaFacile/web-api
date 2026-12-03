<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Support;

/**
 * Hand-off between a model's `updating`/`deleting` guard and the {@see ProtectedRecordBuilder}: a model operation that
 * passed its guard registers the key it is about to write, so the single-row query Eloquent builds for it is accepted.
 * A mass update or delete never registers a key and is refused.
 */
final class ModelMutationPermit
{
    private static ?string $key = null;

    public static function allow(string $key): void
    {
        self::$key = $key;
    }

    /**
     * Consume the permit for the given key.
     */
    public static function consume(string $key): bool
    {
        $allowed = self::$key !== null && self::$key === $key;
        self::$key = null;

        return $allowed;
    }
}
