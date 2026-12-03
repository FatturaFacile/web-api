<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DangerousGoods\Domain\Enums\QuantityBasis;
use Modules\DangerousGoods\Domain\Enums\SignalWord;
use Modules\DangerousGoods\Domain\Services\UfiCode;

/**
 * Create or change the dangerous goods, CLP / GHS / REACH and OPChim profile of a product.
 */
final class SaveProductProfileRequest extends FormRequest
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
            'is_dangerous_good' => ['required', 'boolean'],
            'adr_un_catalog_id' => ['nullable', 'uuid', Rule::exists('adr_un_catalog', 'id')->whereNull('deleted_at')->where(static fn ($query) => $query->where(static fn ($inner) => $inner->whereNull('tenant_id')->orWhere('tenant_id', $tenantId)))],
            'custom_technical_name_it' => ['nullable', 'string', 'max:300'],
            'custom_technical_name_de' => ['nullable', 'string', 'max:300'],
            'custom_technical_name_fr' => ['nullable', 'string', 'max:300'],
            'custom_technical_name_en' => ['nullable', 'string', 'max:300'],
            'net_explosive_mass_kg' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'density_kg_l' => ['nullable', 'numeric', 'gt:0', 'max:30'],
            'content_per_unit' => ['nullable', 'numeric', 'gt:0', 'max:1000000'],
            'content_unit' => ['nullable', Rule::enum(QuantityBasis::class)],
            'is_limited_quantity' => ['sometimes', 'boolean'],
            'is_excepted_quantity' => ['sometimes', 'boolean'],
            'ghs_pictograms' => ['nullable', 'array', 'max:9'],
            'ghs_pictograms.*' => ['string', 'regex:/^GHS0[1-9]$/', 'distinct'],
            'signal_word' => ['nullable', Rule::enum(SignalWord::class)],
            'hazard_statements' => ['nullable', 'array', 'max:60'],
            'hazard_statements.*' => ['string', 'regex:/^(EUH|H)\d{3}[A-Za-z]{0,2}(\+H\d{3}[A-Za-z]{0,2})*$/', 'distinct'],
            'precautionary_statements' => ['nullable', 'array', 'max:80'],
            'precautionary_statements.*' => ['string', 'regex:/^P\d{3}(\+P\d{3})*$/', 'distinct'],
            'ufi_code' => ['nullable', 'string', 'max:19', static function (string $attribute, mixed $value, Closure $fail): void {
                if (app(UfiCode::class)->normalize((string) $value) === null) {
                    $fail($attribute);
                }
            }],
            'swiss_rpc_szid' => ['nullable', 'string', 'max:40'],
            'cas_numbers' => ['nullable', 'array', 'max:50'],
            'cas_numbers.*' => ['string', 'regex:/^\d{2,7}-\d{2}-\d$/'],
            'ec_numbers' => ['nullable', 'array', 'max:50'],
            'ec_numbers.*' => ['string', 'regex:/^\d{3}-\d{3}-\d$/'],
            'storage_class_trgs510' => ['nullable', 'string', 'max:20'],
            'suva_vkf_notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
