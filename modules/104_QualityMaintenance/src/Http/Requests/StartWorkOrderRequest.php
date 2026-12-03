<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Requests;

/**
 * Starts a work order; stops_asset tells whether the asset is stopped (downtime counted) while it is worked on.
 */
final class StartWorkOrderRequest extends QmcRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'stops_asset' => ['sometimes', 'boolean'],
        ];
    }
}
