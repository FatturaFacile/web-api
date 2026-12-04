<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Requests;

use App\Http\Requests\Concerns\TenantScopedRules;
use Illuminate\Foundation\Http\FormRequest;

/**
 * Preview (dry run) or creation of a billing run: the agreement, the period and optionally the chosen sources. With
 * `generate` the created run is numbered and its artefacts are stored at once.
 */
final class RunRequest extends FormRequest
{
    use TenantScopedRules;

    /**
     * Access is decided by the module.access middleware and the policy.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'agreement_id' => ['required', 'uuid', $this->tenantOwns('sp_self_billing_agreements')],
            'period_from' => ['required', 'date_format:Y-m-d'],
            'period_to' => ['required', 'date_format:Y-m-d', 'after_or_equal:period_from'],
            'source_ids' => ['nullable', 'array', 'min:1', 'max:500'],
            'source_ids.*' => ['uuid', 'distinct'],
            'generate' => ['nullable', 'boolean'],
        ];
    }
}
