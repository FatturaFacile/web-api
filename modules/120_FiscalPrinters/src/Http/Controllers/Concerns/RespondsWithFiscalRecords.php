<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * User, paging and message lookup shared by the controllers of the module.
 */
trait RespondsWithFiscalRecords
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function message(string $key): string
    {
        return __('fiscal_printers.messages.'.$key);
    }

    /**
     * @param  class-string<JsonResource>  $resource
     * @param  LengthAwarePaginator<int, *>  $page
     * @param  array<string, mixed>  $meta
     */
    private function paged(LengthAwarePaginator $page, string $resource, array $meta = []): JsonResponse
    {
        return $this->successResponse($resource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(), ...$meta,
        ]);
    }
}
