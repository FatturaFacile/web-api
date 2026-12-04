<?php

declare(strict_types=1);

arch('the collaboration domain is pure: no HTTP layer, no Eloquent models, no application layer and no facades')
    ->expect('Modules\CollaborationWorkspace\Domain')
    ->not->toUse(['Modules\CollaborationWorkspace\Http', 'Modules\CollaborationWorkspace\Models', 'Modules\CollaborationWorkspace\Application', 'Modules\CollaborationWorkspace\Infrastructure', 'Illuminate\Database', 'Illuminate\Support\Facades\DB', 'Illuminate\Support\Facades\Http']);

arch('the collaboration controllers keep no database facade')
    ->expect('Modules\CollaborationWorkspace\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the collaboration enums are enums')
    ->expect('Modules\CollaborationWorkspace\Domain\Enums')
    ->toBeEnums();

arch('the collaboration models are final enterprise models')
    ->expect('Modules\CollaborationWorkspace\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the collaboration requests, resources and jobs are final')
    ->expect(['Modules\CollaborationWorkspace\Http\Requests', 'Modules\CollaborationWorkspace\Http\Resources', 'Modules\CollaborationWorkspace\Jobs'])
    ->toBeFinal();
