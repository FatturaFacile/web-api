<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;

/**
 * Replaces the packaging levels of a product.
 */
final class SaveProductPackagingRequest extends FormRequest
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
        return ['levels' => ['present', 'array', 'max:3']] + self::levelRules('levels.*.');
    }

    /**
     * Rules of one level payload, shared with the estimate request.
     *
     * @return array<string, mixed>
     */
    public static function levelRules(string $prefix): array
    {
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            $prefix.'level' => ['required', Rule::enum(PackagingLevel::class), 'distinct'],
            $prefix.'material' => ['required', Rule::enum(PackagingMaterial::class)],
            $prefix.'units_per_package' => ['required', 'integer', 'min:1', 'max:1000000'],
            $prefix.'packaging_unit_weight_kg' => ['required', 'numeric', 'min:0', 'max:100000'],
            $prefix.'returnable_container_type_id' => ['nullable', 'uuid', Rule::exists('returnable_container_types', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')],
            $prefix.'swico_sens_tariff_code_ch' => ['nullable', 'string', 'max:60'],
            $prefix.'inobat_battery_category_ch' => ['nullable', 'string', 'max:60'],
            $prefix.'vetroswiss_prs_code_ch' => ['nullable', 'string', 'max:60'],
            $prefix.'battery_weight_kg' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            $prefix.'units_subject_to_vrg' => ['nullable', 'integer', 'min:0', 'max:1000000'],
            $prefix.'conai_paid_upstream' => ['sometimes', 'boolean'],
        ];
    }
}
