<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\IndustrialIot\Http\Requests\Concerns\IotRules;

/**
 * Dry-run validation of a node mapping for a protocol.
 */
final class ValidateMappingsRequest extends FormRequest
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
        return ['protocol_type' => $this->protocolRule()] + $this->mappingRules();
    }
}
