<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Requests;

use Closure;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\LlmProvider;
use Modules\AiGovernance\Domain\Enums\RegionCode;

/**
 * Create or change a routing rule of the sovereign LLM router. The key of the provider is write only (`api_key`): it is stored encrypted and never returned.
 */
final class SaveRoutingPolicyRequest extends FormRequest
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

        return [
            'data_sensitivity_class' => [$required, Rule::in(DataSensitivityClass::values())],
            'feature_module' => ['sometimes', 'nullable', Rule::in(FeatureCode::values())],
            'primary_provider' => [$required, Rule::in(LlmProvider::values())],
            'fallback_provider' => ['sometimes', 'nullable', Rule::in(LlmProvider::values())],
            'model_name' => [$required, 'string', 'max:120'],
            'endpoint_url' => ['sometimes', 'nullable', 'string', 'max:500', $this->safeEndpoint('primary_provider')],
            'region_code' => ['sometimes', 'nullable', Rule::in(RegionCode::values())],
            'is_sovereign_local' => ['sometimes', 'boolean'],
            'zero_data_retention' => ['sometimes', 'boolean'],
            'fallback_model_name' => ['sometimes', 'nullable', 'string', 'max:120'],
            'fallback_endpoint_url' => ['sometimes', 'nullable', 'string', 'max:500', $this->safeEndpoint('fallback_provider')],
            'fallback_region_code' => ['sometimes', 'nullable', Rule::in(RegionCode::values())],
            'fallback_zero_data_retention' => ['sometimes', 'boolean'],
            'api_key' => ['sometimes', 'nullable', 'string', 'max:500'],
            'max_tokens_per_request' => ['sometimes', 'integer', 'min:16', 'max:200000'],
            'temperature_cap' => ['sometimes', 'numeric', 'min:0', 'max:2'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }

    /**
     * The validated payload with the key mapped to its encrypted column.
     *
     * @return array<string, mixed>
     */
    public function payload(): array
    {
        $data = $this->validated();

        if (array_key_exists('api_key', $data)) {
            $data['encrypted_api_key'] = $data['api_key'];
            unset($data['api_key']);
        }

        return $data;
    }

    /**
     * An endpoint is an http(s) URL; a cloud provider needs https and no private or reserved address, and the cloud metadata address is never allowed.
     */
    private function safeEndpoint(string $providerField): Closure
    {
        return function (string $attribute, mixed $value, Closure $fail) use ($providerField): void {
            if ($value === null || $value === '') {
                return;
            }

            $parts = parse_url((string) $value);
            $host = strtolower((string) ($parts['host'] ?? ''));
            $scheme = strtolower((string) ($parts['scheme'] ?? ''));
            $provider = LlmProvider::tryFrom((string) $this->input($providerField));
            $local = $provider?->isLocal() ?? false;

            if ($host === '' || ! in_array($scheme, ['http', 'https'], true) || str_starts_with($host, '169.254.') || $host === 'metadata.google.internal') {
                $fail('invalid_endpoint');

                return;
            }

            if (! $local && ($scheme !== 'https' || (filter_var($host, FILTER_VALIDATE_IP) !== false && filter_var($host, FILTER_VALIDATE_IP, FILTER_FLAG_NO_PRIV_RANGE | FILTER_FLAG_NO_RES_RANGE) === false) || $host === 'localhost')) {
                $fail('invalid_endpoint');
            }
        };
    }
}
