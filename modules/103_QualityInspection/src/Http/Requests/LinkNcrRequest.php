<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Http\Requests;

/**
 * Links one more NCR to an 8D investigation.
 */
final class LinkNcrRequest extends QiFormRequest
{
    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return ['ncr_id' => ['required', 'uuid', $this->ownRow('qi_ncrs')]];
    }
}
