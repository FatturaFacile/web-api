<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Requests;

/**
 * Payload to create or change a rating zone of the company.
 */
final class ZoneRequest extends TransportationFormRequest
{
    protected function prepareForValidation(): void
    {
        $merge = [];

        foreach (['code', 'country'] as $field) {
            if (is_string($this->input($field))) {
                $merge[$field] = strtoupper(trim($this->input($field)));
            }
        }

        $this->merge($merge);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->forMethod([
            'country' => ['required', 'string', 'size:2', 'alpha'],
            'code' => ['required', 'string', 'max:30', $this->uniqueIn('tms_zones', 'code', ['country'])],
            'name' => ['required', 'string', 'max:120'],
            'is_active' => ['sometimes', 'boolean'],
        ]);
    }
}
