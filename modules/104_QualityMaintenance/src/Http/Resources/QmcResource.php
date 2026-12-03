<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use DateTimeInterface;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * Base of the resources of the quality-maintenance module: decimals are returned as numbers, dates as Y-m-d, timestamps as ISO 8601.
 */
abstract class QmcResource extends JsonResource
{
    protected function dec(mixed $value): ?float
    {
        return $value === null || $value === '' ? null : (float) $value;
    }

    protected function day(mixed $value): ?string
    {
        return $value instanceof DateTimeInterface ? $value->format('Y-m-d') : ($value === null ? null : substr((string) $value, 0, 10));
    }

    protected function stamp(mixed $value): ?string
    {
        return $value instanceof DateTimeInterface ? $value->format(DateTimeInterface::ATOM) : ($value === null ? null : (string) $value);
    }
}
