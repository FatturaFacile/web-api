<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * The terminal whose catalog snapshot is requested.
 */
final class CatalogSnapshotRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'pos_terminal_id' => ['required', 'uuid', Rule::exists('pos_terminals', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')],
        ];
    }
}
