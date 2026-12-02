<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Exceptions;

use LogicException;

/**
 * An attempt to change or delete an append-only audit record.
 */
final class ImmutableRecordException extends LogicException
{
    public static function forUpdate(string $model): self
    {
        return new self("The audit record [{$model}] is append-only and cannot be updated.");
    }

    public static function forDeletion(string $model): self
    {
        return new self("The audit record [{$model}] is append-only and cannot be deleted.");
    }
}
