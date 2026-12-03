<?php

declare(strict_types=1);

arch('the industrial EAM domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\IndustrialEam\Domain')
    ->not->toUse(['Modules\IndustrialEam\Http', 'Modules\IndustrialEam\Models', 'Modules\IndustrialEam\Application', 'Illuminate\Database', 'Illuminate\Support\Facades']);

arch('the controllers orchestrate only: no database facade and no domain services')
    ->expect('Modules\IndustrialEam\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\IndustrialEam\Domain\Services']);

arch('the enumerations are backed enums')
    ->expect('Modules\IndustrialEam\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\IndustrialEam\Domain\Enums\Concerns');

arch('the models extend the enterprise base model')
    ->expect('Modules\IndustrialEam\Models')
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('requests and resources live in the HTTP layer and are final')
    ->expect(['Modules\IndustrialEam\Http\Requests', 'Modules\IndustrialEam\Http\Resources'])
    ->toBeFinal();

arch('the safety strategies implement the strategy contract')
    ->expect(['Modules\IndustrialEam\Domain\Strategies\ChSuvaEkAsPrSGMacchineStrategy', 'Modules\IndustrialEam\Domain\Strategies\ItDlgs81AllegatoVIMacchineInailStrategy'])
    ->toImplement('Modules\IndustrialEam\Domain\Strategies\IndustrialSafetyMaintenanceStrategy');

arch('the work order and spare services reach the inventory only through the stock gateway')
    ->expect(['Modules\IndustrialEam\Application\Services\WorkOrderService', 'Modules\IndustrialEam\Application\Services\SpareService', 'Modules\IndustrialEam\Application\Services\PlanService'])
    ->not->toUse(['Modules\Inventory', 'App\Services\Inventory', 'App\Models\Product', 'App\Models\Warehouse']);

arch('the work order service reaches the work center calendar only through the capacity port')
    ->expect('Modules\IndustrialEam\Application\Services\WorkOrderService')
    ->not->toUse(['Modules\IndustrialEam\Models\EamCapacityBlock', 'Modules\IndustrialEam\Application\Services\InternalCapacityBlockAdapter']);

arch('the module does not depend on other business modules')
    ->expect('Modules\IndustrialEam')
    ->not->toUse(['Modules\Cmms', 'Modules\QualityMaintenance', 'Modules\Manufacturing', 'Modules\AssetManagement', 'Modules\Procurement']);

arch('the module does not leak into the enterprise packages')
    ->expect('Enterprise')
    ->not->toUse('Modules\IndustrialEam');

arch('the module leaves no debug call behind')
    ->expect('Modules\IndustrialEam')
    ->not->toUse(['dd', 'dump', 'ray', 'var_dump', 'print_r', 'die', 'exit']);
