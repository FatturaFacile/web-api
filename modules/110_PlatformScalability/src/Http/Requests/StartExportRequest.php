<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Http\Requests;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PlatformScalability\Support\DataSources;
use Modules\PlatformScalability\Support\Export\RowWriters;

/**
 * Starts a background export. The user needs read access to the module of the dataset.
 */
final class StartExportRequest extends FormRequest
{
    public function authorize(): bool
    {
        $resource = (string) $this->input('resource');
        $sources = app(DataSources::class)->all();
        $user = $this->user();

        // An unknown resource fails validation (422) instead of authorization.
        return ! isset($sources[$resource]) || ($user instanceof User && app(ModuleAccessGate::class)->allows($user, app(TenantContext::class)->getTenantId(), $sources[$resource]->module, 'read'));
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'resource' => ['required', 'string', Rule::in(array_keys(app(DataSources::class)->all()))],
            'format' => ['required', 'string', Rule::in(RowWriters::FORMATS)],
            'search' => ['nullable', 'string', 'max:120'],
            'filter' => ['nullable', 'array'],
            'filter.*' => ['nullable', 'string', 'max:120'],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date'],
        ];
    }
}
