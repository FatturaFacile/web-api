<?php

declare(strict_types=1);

arch('the job cost allocation domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\JobCostAllocation\Domain')
    ->not->toUse(['Modules\JobCostAllocation\Http', 'Modules\JobCostAllocation\Models', 'Modules\JobCostAllocation\Application', 'Illuminate\Database', 'Illuminate\Support\Facades']);

arch('the controllers orchestrate only: no database facade and no domain services')
    ->expect('Modules\JobCostAllocation\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\JobCostAllocation\Domain\Services']);

arch('the enumerations are backed enums')
    ->expect('Modules\JobCostAllocation\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\JobCostAllocation\Domain\Enums\Concerns');

arch('the models extend the enterprise base model')
    ->expect('Modules\JobCostAllocation\Models')
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('requests and resources live in the HTTP layer and are final')
    ->expect(['Modules\JobCostAllocation\Http\Requests', 'Modules\JobCostAllocation\Http\Resources'])
    ->toBeFinal();

arch('the database source implements the source contract of the application layer')
    ->expect('Modules\JobCostAllocation\Infrastructure\DatabaseJobCostSource')
    ->toImplement('Modules\JobCostAllocation\Application\Contracts\JobCostSource');

arch('the module does not leak into the enterprise packages')
    ->expect('Enterprise')
    ->not->toUse('Modules\JobCostAllocation');
