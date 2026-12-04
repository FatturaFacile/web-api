<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\MultiBranch\Domain\Enums\Art36RegimeType;

/** Create or change a separate VAT activity of Art. 36 DPR 633/72. */
final class SaveVatActivityRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'activity_code' => [$required, 'string', 'max:30', 'regex:/^[A-Za-z0-9._\-]+$/', Rule::unique('separate_vat_activities_art36', 'activity_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))],
            'ateco_code' => ['nullable', 'string', 'regex:/^\d{2}(\.\d{1,2}(\.\d{1,2})?)?$/'],
            'description' => [$required, 'string', 'max:255'],
            'regime_type' => [$required, Rule::in(Art36RegimeType::values())],
            'pro_rata_deduction_pct' => ['sometimes', 'numeric', 'between:0,100'],
            'is_main_activity' => ['sometimes', 'boolean'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
