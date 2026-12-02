<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests\Concerns;

use Closure;
use Modules\Projects\Support\IsoWeek;

/**
 * Validation rule for an ISO week written `2026-W49` (weeks that do not exist, like 2027-W53, are refused).
 */
trait ValidatesIsoWeek
{
    /**
     * @return Closure(string, mixed, Closure(string): void): void
     */
    protected function isoWeekRule(): Closure
    {
        return static function (string $attribute, mixed $value, Closure $fail): void {
            if (! is_string($value) || ! IsoWeek::isValid($value)) {
                $fail(__('projects_errors.weekly.invalid_week', ['week' => is_scalar($value) ? (string) $value : '']));
            }
        };
    }
}
