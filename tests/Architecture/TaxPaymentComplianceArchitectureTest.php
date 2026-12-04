<?php

declare(strict_types=1);

arch('the tax payment domain is pure: no HTTP layer, no Eloquent models, no application or infrastructure layer and no database facade')
    ->expect('Modules\TaxPaymentCompliance\Domain')
    ->not->toUse(['Modules\TaxPaymentCompliance\Http', 'Modules\TaxPaymentCompliance\Models', 'Modules\TaxPaymentCompliance\Application', 'Modules\TaxPaymentCompliance\Infrastructure', 'Illuminate\Database', 'Illuminate\Support\Facades']);

arch('the controllers orchestrate only: no database facade and no domain services')
    ->expect('Modules\TaxPaymentCompliance\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\TaxPaymentCompliance\Domain\Services']);

arch('the enumerations are backed enums')
    ->expect('Modules\TaxPaymentCompliance\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\TaxPaymentCompliance\Domain\Enums\Concerns');

arch('the country strategies implement the compliance strategy contract')
    ->expect(['Modules\TaxPaymentCompliance\Application\Strategies\ItF24CbiEntratelRavvedimentoStrategy', 'Modules\TaxPaymentCompliance\Application\Strategies\ChEstvCantonalTaxInstallmentsStrategy'])
    ->toImplement('Modules\TaxPaymentCompliance\Domain\Strategies\ITaxPaymentComplianceStrategy');

arch('the strategy contract is an interface')
    ->expect('Modules\TaxPaymentCompliance\Domain\Strategies\ITaxPaymentComplianceStrategy')
    ->toBeInterface();

arch('the models extend the enterprise base model')
    ->expect('Modules\TaxPaymentCompliance\Models')
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('requests, resources, commands and queries are final')
    ->expect(['Modules\TaxPaymentCompliance\Http\Requests', 'Modules\TaxPaymentCompliance\Http\Resources', 'Modules\TaxPaymentCompliance\Application\Commands', 'Modules\TaxPaymentCompliance\Application\Queries'])
    ->toBeFinal();

arch('commands and queries are read only data carriers')
    ->expect(['Modules\TaxPaymentCompliance\Application\Commands', 'Modules\TaxPaymentCompliance\Application\Queries'])
    ->toBeReadonly();

arch('the module does not leak into the enterprise packages')
    ->expect('Enterprise')
    ->not->toUse('Modules\TaxPaymentCompliance');
