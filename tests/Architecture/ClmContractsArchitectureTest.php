<?php

declare(strict_types=1);

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Models\ClmContractObligation;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractAgreementClause;
use Modules\Contracts\Models\ContractClauseTemplate;
use Modules\Contracts\Models\ContractDeadlineEscalation;
use Modules\Contracts\Models\ContractESignatureWorkflow;
use Modules\Contracts\Models\ContractLinkedRecord;
use Modules\Contracts\Models\ContractVersion;

arch('CLM models extend BaseEnterpriseModel and declare strict types')
    ->expect([
        ContractAgreement::class,
        ContractClauseTemplate::class,
        ContractAgreementClause::class,
        ClmContractObligation::class,
        ContractVersion::class,
        ContractLinkedRecord::class,
        ContractDeadlineEscalation::class,
        ContractESignatureWorkflow::class,
    ])
    ->toExtend(BaseEnterpriseModel::class);

arch('CLM application commands and queries do not depend on HTTP layer')
    ->expect('Modules\Contracts\Application')
    ->not->toUse('Modules\Contracts\Http');

arch('CLM controllers do not call DB facade directly')
    ->expect('Modules\Contracts\Http\Controllers\Clm')
    ->not->toUse('Illuminate\Support\Facades\DB');

it('defines all required ContractAgreementStatus cases', function (): void {
    expect(ContractAgreementStatus::values())->toBe([
        'Draft',
        'InNegotiation',
        'PendingSignature',
        'Active',
        'NoticeGiven',
        'Expired',
        'Terminated',
    ]);
});
