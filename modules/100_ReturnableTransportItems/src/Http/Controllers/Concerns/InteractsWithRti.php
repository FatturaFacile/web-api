<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Controllers\Concerns;

use App\Models\Contact;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Application\Services\RtiDictionary;

trait InteractsWithRti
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

    /** API message of the module in the language of the request (translation store, RTI.MSG.<key>). */
    private function message(string $key): string
    {
        return app(RtiDictionary::class)->text(request()->user()->locale ?? app()->getLocale(), 'RTI.MSG.'.$key);
    }

    /**
     * Attaches the name of the counterparty to every record (one query for the whole list).
     *
     * @param  iterable<Model>  $models
     */
    private function named(iterable $models): void
    {
        $list = is_array($models) ? $models : iterator_to_array($models, false);
        $ids = array_values(array_unique(array_filter(array_map(static fn (Model $model): ?string => $model->getAttribute('counterparty_id'), $list))));

        if ($ids === []) {
            return;
        }

        $names = Contact::query()->whereIn('id', $ids)->get()->mapWithKeys(static fn (Contact $contact): array => [(string) $contact->getKey() => (string) ($contact->company_name ?: trim((string) $contact->first_name.' '.(string) $contact->last_name))]);

        foreach ($list as $model) {
            $model->setAttribute('counterparty_name', $names[$model->getAttribute('counterparty_id')] ?? '');
        }
    }

    /**
     * @param  class-string<JsonResource>  $resource
     */
    private function paged(LengthAwarePaginator $page, string $resource): JsonResponse
    {
        $this->named($page->items());

        return $this->successResponse($resource::collection($page->items()), $this->message('listed'), 200, [
            'current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage(),
        ]);
    }
}
