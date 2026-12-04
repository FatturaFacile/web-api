<?php

declare(strict_types=1);

namespace Modules\Transportation\Http\Requests;

/**
 * Payload to create or change a postcode prefix of a zone of the company.
 */
final class ZonePrefixRequest extends TransportationFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $rules = $this->forMethod([
            'postcode_prefix' => ['required', 'string', 'max:12', 'regex:/^[A-Za-z0-9 -]+$/'],
        ]);

        return $this->isMethod('POST') ? ['zone_id' => ['required', 'uuid', $this->ownRow('tms_zones')], ...$rules] : $rules;
    }
}
