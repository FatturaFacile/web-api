<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Controllers\Concerns;

/**
 * User, paging and message lookup of the request for the planning controllers.
 */
trait InteractsWithPlanning
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function perPage(int $default = 25): int
    {
        return max(1, min(100, (int) request()->query('per_page', $default)));
    }

    private function message(string $key): string
    {
        return __('strategic_financial_planning.messages.'.$key);
    }

    private function locale(): string
    {
        $locale = substr(app()->getLocale(), 0, 2);

        return in_array($locale, ['it', 'en', 'de', 'fr'], true) ? $locale : 'en';
    }
}
