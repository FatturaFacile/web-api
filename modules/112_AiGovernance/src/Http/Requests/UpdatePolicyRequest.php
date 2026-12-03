<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Requests;

use Closure;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiGovernance\Domain\Enums\PiiEntityType;
use Modules\AiGovernance\Domain\Enums\RedactionMode;

/**
 * Change the AI policy of the company (redaction, vault, human review, zero data retention, regions, detectors).
 */
final class UpdatePolicyRequest extends FormRequest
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
        return [
            'is_ai_enabled' => ['sometimes', 'boolean'],
            'default_redaction_mode' => ['sometimes', Rule::in(RedactionMode::values())],
            'vault_ttl_seconds' => ['sometimes', 'integer', 'min:30', 'max:3600'],
            'require_hitl_for_accounting' => ['sometimes', 'boolean'],
            'require_hitl_for_tax' => ['sometimes', 'boolean'],
            'require_hitl_for_hr' => ['sometimes', 'boolean'],
            'zero_data_retention_enforced' => ['sometimes', 'boolean'],
            'allowed_regions' => ['sometimes', 'array', 'min:1'],
            'allowed_regions.*' => ['string', Rule::in(['CH', 'EU', 'GLOBAL'])],
            'pii_entity_rules' => ['sometimes', 'array'],
            'pii_entity_rules.*' => ['array'],
            'pii_entity_rules.*.enabled' => ['sometimes', 'boolean'],
            'pii_entity_rules.*.patterns' => ['sometimes', 'array', 'max:10'],
            'pii_entity_rules.*.patterns.*' => ['string', 'max:300', $this->validPattern()],
        ];
    }

    /**
     * @return array<int, Closure>
     */
    public function after(): array
    {
        return [function ($validator): void {
            foreach (array_keys((array) $this->input('pii_entity_rules', [])) as $type) {
                if (! in_array($type, PiiEntityType::values(), true)) {
                    $validator->errors()->add('pii_entity_rules.'.$type, 'unknown_entity_type');
                }
            }
        }];
    }

    /**
     * A custom pattern is a PCRE expression with delimiters that compiles.
     */
    private function validPattern(): Closure
    {
        return static function (string $attribute, mixed $value, Closure $fail): void {
            if (! is_string($value) || @preg_match($value, '') === false) {
                $fail('invalid_pattern');
            }
        };
    }
}
