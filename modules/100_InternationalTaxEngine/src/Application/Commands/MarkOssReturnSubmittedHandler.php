<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Modules\InternationalTaxEngine\Domain\Enums\ReturnStatus;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Models\OssReturn;

final readonly class MarkOssReturnSubmittedHandler
{
    public function handle(MarkOssReturnSubmittedCommand $command): OssReturn
    {
        $return = OssReturn::query()->with('lines')->find($command->returnId) ?? throw TaxEngineException::because('return_not_found', [], 404);

        if ($return->status !== ReturnStatus::Exported) {
            throw TaxEngineException::because('return_not_exported', ['quarter' => $return->quarter_period], 409);
        }

        $return->forceFill(['status' => ReturnStatus::Submitted->value])->save();

        return $return;
    }
}
