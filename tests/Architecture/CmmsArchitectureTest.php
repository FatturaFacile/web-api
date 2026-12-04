<?php

declare(strict_types=1);

arch('the CMMS domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\Cmms\Domain')
    ->not->toUse(['Modules\Cmms\Http', 'Modules\Cmms\Models', 'Modules\Cmms\Application', 'Illuminate\Database', 'Illuminate\Support\Facades']);

arch('the controllers orchestrate only: no database facade and no domain services')
    ->expect('Modules\Cmms\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\Cmms\Domain\Services']);

arch('the enumerations are backed enums')
    ->expect('Modules\Cmms\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\Cmms\Domain\Enums\Concerns');

arch('the models extend the enterprise base model')
    ->expect('Modules\Cmms\Models')
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('requests and resources live in the HTTP layer and are final')
    ->expect(['Modules\Cmms\Http\Requests', 'Modules\Cmms\Http\Resources'])
    ->toBeFinal();

arch('the module reaches the inventory and procurement only through its gateways')
    ->expect(['Modules\Cmms\Application\Services\WorkOrderService', 'Modules\Cmms\Application\Services\ReorderService', 'Modules\Cmms\Application\Services\SparePartService'])
    ->not->toUse(['Modules\Procurement', 'Modules\Inventory', 'App\Services\Inventory']);

arch('the module does not leak into the enterprise packages')
    ->expect('Enterprise')
    ->not->toUse('Modules\Cmms');
