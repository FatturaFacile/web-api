<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

/**
 * Cancels a pool booking that has not started (no payload).
 */
final class CancelPoolBookingRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [];
    }
}
