<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialEam\Application\Services\EamDictionary;

/**
 * User, paging, language and message lookup of the request for the EAM controllers.
 */
trait InteractsWithEam
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function userName(): ?string
    {
        $name = request()->user()?->name;

        return is_string($name) ? $name : null;
    }

    private function locale(): string
    {
        return app(EamDictionary::class)->locale();
    }

    private function perPage(int $default = 25): int
    {
        return max(1, min(100, (int) request()->query('per_page', $default)));
    }

    /** API message of the module in the language of the request (translation store, EAM.MSG.<key>). */
    private function message(string $key): string
    {
        return app(EamDictionary::class)->text($this->locale(), 'EAM.MSG.'.$key);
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
