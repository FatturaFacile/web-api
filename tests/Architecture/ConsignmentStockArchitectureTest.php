<?php

declare(strict_types=1);

arch('the consignment stock domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\ConsignmentStock\Domain')
    ->not->toUse(['Modules\ConsignmentStock\Http', 'Modules\ConsignmentStock\Models', 'Modules\ConsignmentStock\Application', 'Illuminate\Database', 'Illuminate\Support\Facades']);

arch('the controllers orchestrate only: no database facade and no domain services')
    ->expect('Modules\ConsignmentStock\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\ConsignmentStock\Domain\Services']);

arch('the enumerations are backed enums')
    ->expect('Modules\ConsignmentStock\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\ConsignmentStock\Domain\Enums\Concerns');

arch('the fiscal strategies implement the strategy contract')
    ->expect('Modules\ConsignmentStock\Domain\Fiscal\ItArt6Dpr633CallOffStockArt41BisStrategy')
    ->toImplement('Modules\ConsignmentStock\Domain\Fiscal\ConsignmentStockFiscalStrategy');

arch('the Swiss fiscal strategy implements the strategy contract')
    ->expect('Modules\ConsignmentStock\Domain\Fiscal\ChKonsignationslagerZollMwStStrategy')
    ->toImplement('Modules\ConsignmentStock\Domain\Fiscal\ConsignmentStockFiscalStrategy');

arch('the models extend the enterprise base model')
    ->expect('Modules\ConsignmentStock\Models')
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('requests and resources live in the HTTP layer and are final')
    ->expect(['Modules\ConsignmentStock\Http\Requests', 'Modules\ConsignmentStock\Http\Resources'])
    ->toBeFinal();

arch('the module does not leak into the enterprise packages')
    ->expect('Enterprise')
    ->not->toUse('Modules\ConsignmentStock');
