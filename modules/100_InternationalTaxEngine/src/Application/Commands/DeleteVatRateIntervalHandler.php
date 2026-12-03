<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Models\VatRateInterval;

final readonly class DeleteVatRateIntervalHandler
{
    public function handle(DeleteVatRateIntervalCommand $command): void
    {
        $interval = VatRateInterval::query()->find($command->intervalId) ?? throw TaxEngineException::because('interval_not_found', [], 404);

        if ($interval->tenant_id === null) {
            throw TaxEngineException::because('global_reference_read_only', [], 403);
        }

        $interval->delete();
    }
}
