<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\RmaEngine\Application\Commands\GenerateReturnLabelCommand;
use Modules\RmaEngine\Application\Services\ReturnLabelIssuer;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Books the return waybill of an approved return and moves it to InTransit.
 */
final readonly class GenerateReturnLabelHandler
{
    public function __construct(private ReturnLabelIssuer $labels) {}

    public function handle(GenerateReturnLabelCommand $command): RmaAuthorization
    {
        return DB::transaction(function () use ($command): RmaAuthorization {
            $rma = RmaAuthorization::query()->with('lines')->whereKey($command->rmaId)->lockForUpdate()->firstOrFail();

            return $this->labels->issue($rma, $command->carrierCode, $command->userId)->refresh()->load('lines');
        });
    }
}
