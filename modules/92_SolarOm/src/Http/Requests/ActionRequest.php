<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

/**
 * A write action that takes no input (generate the regulatory calendar, certify a washing, prepare an RMA dossier).
 */
final class ActionRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [];
    }
}
