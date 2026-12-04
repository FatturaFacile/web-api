<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Requests\Scanning;

/**
 * One scan of a guided flow to check, without posting anything.
 */
final class ScanVerifyRequest extends ScanWorkflowRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->sharedRules();
    }
}
