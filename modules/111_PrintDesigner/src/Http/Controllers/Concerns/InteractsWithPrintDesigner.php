<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Controllers\Concerns;

/**
 * User and message lookup of the print designer controllers.
 */
trait InteractsWithPrintDesigner
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function message(string $key): string
    {
        return __('print_designer.messages.'.$key);
    }
}
