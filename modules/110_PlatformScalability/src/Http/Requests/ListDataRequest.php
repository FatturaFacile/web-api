<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Requests;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Illuminate\Foundation\Http\FormRequest;
use Modules\PlatformScalability\Support\DataSources;

/**
 * Paging, sorting, filtering and search parameters of a dataset (the column whitelists are applied by DataQuery). Read access to the module of the
 * dataset is required, on top of the module access of the route.
 */
final class ListDataRequest extends FormRequest
{
    public function authorize(): bool
    {
        $source = app(DataSources::class)->get((string) $this->route('resource'));
        $user = $this->user();

        return $user instanceof User && app(ModuleAccessGate::class)->allows($user, app(TenantContext::class)->getTenantId(), $source->module, 'read');
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:'.(int) config('scalability.streaming.max_page_size', 200)],
            'pagination' => ['nullable', 'in:offset,cursor'],
            'cursor' => ['nullable', 'string', 'max:500'],
            'total' => ['nullable', 'boolean'],
            'sort' => ['nullable', 'string', 'max:60'],
            'direction' => ['nullable', 'in:asc,desc'],
            'search' => ['nullable', 'string', 'max:120'],
            'filter' => ['nullable', 'array'],
            'filter.*' => ['nullable', 'string', 'max:120'],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date'],
            'format' => ['nullable', 'in:csv,json,ndjson,xml'],
        ];
    }
}
