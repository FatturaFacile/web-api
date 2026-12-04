<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Models\Concerns;

use Illuminate\Database\Eloquent\Model;
use Modules\SiemAccessLogs\Domain\Exceptions\ImmutableRecordException;

/**
 * An audit record is written once: the model refuses every update and deletion. The hash chain detects what a direct database write could still change.
 */
trait AppendOnly
{
    public static function bootAppendOnly(): void
    {
        static::updating(static function (Model $model): never {
            throw ImmutableRecordException::forUpdate($model::class);
        });

        static::deleting(static function (Model $model): never {
            throw ImmutableRecordException::forDeletion($model::class);
        });
    }

    public function save(array $options = []): bool
    {
        if ($this->exists) {
            throw ImmutableRecordException::forUpdate(static::class);
        }

        return parent::save($options);
    }
}
