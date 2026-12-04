<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PluginMarketplace\Application\Services\PluginDictionary;

/**
 * User, paging and message lookup of the request for the plugin controllers. Messages come from the seeded dictionary (PLUGINS.MSG.<key>).
 */
trait InteractsWithPlugins
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function perPage(int $default = 12): int
    {
        return max(1, min(100, (int) request()->query('per_page', $default)));
    }

    private function page(): int
    {
        return max(1, (int) request()->query('page', 1));
    }

    private function message(string $key): string
    {
        return app(PluginDictionary::class)->message($key);
    }

    private function flag(string $name): ?bool
    {
        $value = request()->query($name);

        return $value === null || $value === '' ? null : filter_var($value, FILTER_VALIDATE_BOOLEAN);
    }

    private function text(string $name): ?string
    {
        $value = request()->query($name);

        return is_string($value) && trim($value) !== '' ? trim($value) : null;
    }

    /**
     * @param  class-string<JsonResource>  $resource
     * @param  LengthAwarePaginator<int, *>  $page
     */
    private function paged(LengthAwarePaginator $page, string $resource): JsonResponse
    {
        return $this->successResponse($resource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }
}
