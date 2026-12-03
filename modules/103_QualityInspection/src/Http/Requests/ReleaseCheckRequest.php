<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

/**
 * The source document (receipt, production order, pick list) whose release is checked.
 */
final class ReleaseCheckRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'source_type' => ['required', 'string', 'max:60'],
            'source_id' => ['required', 'uuid'],
        ];
    }
}
