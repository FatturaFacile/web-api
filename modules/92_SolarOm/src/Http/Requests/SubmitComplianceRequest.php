<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

final class SubmitComplianceRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return ['portal_reference' => ['nullable', 'string', 'max:160']];
    }
}
