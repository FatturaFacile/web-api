<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Illuminate\Validation\Rule;
use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * The decision of a supervisor on an offline event the server could not apply.
 */
final class ConflictResolveRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'action' => ['required', Rule::in(['retry', 'accept', 'discard'])],
            'note' => ['nullable', 'string', 'max:1000'],
        ];
    }
}
