<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;
use Modules\Wms\Scanning\Enums\ConflictPolicy;

/**
 * The company-wide offline conflict policy: what happens to an event the rules refused when it comes from a terminal's queue.
 */
final class ScanSyncSettingRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'conflict_policy' => ['required', 'string', Rule::in(ConflictPolicy::values())],
        ];
    }
}
