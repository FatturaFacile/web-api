<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

use Modules\Wms\Http\Requests\WmsFormRequest;

/**
 * Approves a count session: the differences are posted as a stock adjustment. The session is in the path, no body.
 */
final class ScanReconcileRequest extends WmsFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [];
    }
}
