<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Controllers\Concerns;

use Illuminate\Http\Request;
use Modules\DockScheduling\Application\Services\DockSchedulingDictionary;

trait ResolvesDockContext
{
    private function userId(Request $request): ?string
    {
        $id = $request->user()?->getAuthIdentifier();

        return $id === null ? null : (string) $id;
    }

    /**
     * Success message of the module in the language of the request (DOCK_SCHEDULING.MSG.<code>).
     */
    private function message(string $code, ?string $locale = null): string
    {
        return app(DockSchedulingDictionary::class)->message($locale ?? app()->getLocale(), $code);
    }

    /**
     * @return array{page: int, per_page: int}
     */
    private function paging(Request $request): array
    {
        return ['page' => max(1, (int) $request->query('page', 1)), 'per_page' => min(200, max(1, (int) $request->query('per_page', 50)))];
    }
}
