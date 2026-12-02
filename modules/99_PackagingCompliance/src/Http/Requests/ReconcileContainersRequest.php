<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Reconciles the containers not returned by their due date: one customer, or every customer of the company.
 */
final class ReconcileContainersRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'partner_id' => ['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            'reference_date' => ['nullable', 'date'],
            'emit' => ['sometimes', 'boolean'],
        ];
    }
}
