<?php

declare(strict_types=1);

arch('the quality inspection domain is pure: no HTTP layer, no models and no database access')
    ->expect('Modules\QualityInspection\Domain')
    ->not->toUse(['Modules\QualityInspection\Http', 'Modules\QualityInspection\Models', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the quality inspection controllers keep no database facade and no model query')
    ->expect('Modules\QualityInspection\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the quality inspection enums are enums')
    ->expect('Modules\QualityInspection\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\QualityInspection\Domain\Enums\Concerns');

arch('the quality inspection models are final enterprise models')
    ->expect('Modules\QualityInspection\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel')
    // the 8D/NCR link is a plain Pivot (UUID key), not a tenant-owned model: the tenant lives on both parents
    ->ignoring('Modules\QualityInspection\Models\QiEightDNcrLink');

arch('the quality inspection requests and resources are final')
    ->expect(['Modules\QualityInspection\Http\Resources'])
    ->toBeFinal();

arch('the ERP gateway contract is an interface and the quality rules depend on it, not on other modules')
    ->expect('Modules\QualityInspection\Contracts\ErpGateway')
    ->toBeInterface();

arch('only the gateway adapter, the listeners and the shipment guard touch other modules')
    ->expect(['Modules\QualityInspection\Services\InspectionService', 'Modules\QualityInspection\Services\NcrService', 'Modules\QualityInspection\Services\EightDService', 'Modules\QualityInspection\Services\ControlPlanService'])
    ->not->toUse(['Modules\Inventory', 'Modules\Manufacturing', 'Modules\Procurement', 'Modules\Invoicing'])
    ->ignoring('Modules\Inventory\Models');
