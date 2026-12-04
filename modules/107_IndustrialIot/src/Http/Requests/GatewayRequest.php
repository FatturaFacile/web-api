<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Services\NodeMappingValidator;
use Modules\IndustrialIot\Http\Requests\Concerns\IotRules;

/**
 * Create / update of a machine gateway.
 */
final class GatewayRequest extends FormRequest
{
    use IotRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $tenantId = (string) app(TenantContext::class)->getTenantId();
        $current = $this->route('id');

        return [
            'name' => ['required', 'string', 'max:255'],
            'code' => ['required', 'string', 'max:60', 'regex:~^[A-Za-z0-9_.\-]+$~',
                Rule::unique('industrial_machine_iot_gateways', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($current) ? $current : null)],
            'work_center_id' => ['nullable', 'uuid', $this->tenantExists('mfg_work_centers')],
            'asset_id' => ['nullable', 'uuid'],
            'protocol_type' => $this->protocolRule(),
            'endpoint_url_or_topic' => ['required', 'string', 'max:500'],
            'micro_stop_threshold_seconds' => ['required', 'integer', 'min:1', 'max:86400'],
            'nominal_cycle_time_seconds' => ['required', 'numeric', 'min:0', 'max:999999'],
            'kwh_unit_cost_rate' => ['required', 'numeric', 'min:0', 'max:9999'],
            'is_active' => ['sometimes', 'boolean'],
            'auth_config' => ['sometimes', 'nullable', 'array'],
            'auth_config.username' => ['nullable', 'string', 'max:255'],
            'auth_config.secret' => ['nullable', 'string', 'max:2000'],
            'auth_config.certificate' => ['nullable', 'string', 'max:10000'],
        ] + $this->mappingRules();
    }

    public function after(): array
    {
        return [function (Validator $validator): void {
            $protocol = ProtocolType::tryFrom((string) $this->input('protocol_type'));

            if ($protocol === null) {
                return;
            }

            if (preg_match($protocol->endpointPattern(), (string) $this->input('endpoint_url_or_topic')) !== 1) {
                $validator->errors()->add('endpoint_url_or_topic', __('industrial_iot.errors.endpoint_invalid'));
            }

            $mappings = $this->input('node_mappings');

            foreach (NodeMappingValidator::validate($protocol, is_array($mappings) ? $mappings : []) as $key => $codes) {
                $validator->errors()->add('node_mappings.'.$key, __('industrial_iot.errors.mapping_'.$codes[0]));
            }
        }];
    }
}
