<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Controllers\Concerns;

/**
 * User, locale and message lookup of the request for the tax engine controllers.
 */
trait InteractsWithTaxEngine
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function locale(): string
    {
        return (string) app()->getLocale();
    }

    private function message(string $key): string
    {
        return __('tax_engine.messages.'.$key);
    }
}
