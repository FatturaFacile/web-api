<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Controllers\Concerns;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Application\Services\TaxPaymentDictionary;
use Symfony\Component\HttpFoundation\Response;

trait InteractsWithTaxPayments
{
    private function userId(): ?string
    {
        $id = request()->user()?->getKey();

        return $id === null ? null : (string) $id;
    }

    private function locale(): string
    {
        return (string) (data_get(request()->user(), 'locale') ?? app()->getLocale());
    }

    private function perPage(int $default = 25): int
    {
        return max(1, min(100, (int) request()->query('per_page', $default)));
    }

    /** API message of the module in the language of the request (translation store, TAXPAY.MSG.<key>). */
    private function message(string $key): string
    {
        return app(TaxPaymentDictionary::class)->text($this->locale(), 'TAXPAY.MSG.'.$key);
    }

    /**
     * @param  class-string<JsonResource>  $resource
     */
    private function paged(LengthAwarePaginator $page, string $resource): JsonResponse
    {
        return $this->successResponse($resource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }

    /**
     * @param  array{content: string, file_name: string, mime: string}  $file
     */
    private function fileResponse(array $file): Response
    {
        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['file_name'].'"',
            'Cache-Control' => 'private, no-store',
        ]);
    }
}
