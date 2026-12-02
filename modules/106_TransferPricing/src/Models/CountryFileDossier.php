<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\TransferPricing\Domain\Enums\DossierScope;
use Modules\TransferPricing\Domain\Enums\DossierStatus;

/**
 * Benefit test evidentiary dossier: Italian Documentazione Nazionale (Country File) tables and the Swiss ESTV arm's length / benefit test dossier.
 *
 * @property string|null $run_id
 * @property int $fiscal_year
 * @property DossierScope $scope
 * @property DossierStatus $status
 * @property array<string, mixed> $it_country_file
 * @property array<string, mixed> $ch_estv_dossier
 * @property array<string, mixed> $cost_base_reconciliation
 * @property array<string, mixed>|null $benefit_test_evidence
 * @property string $checksum
 * @property CarbonInterface $generated_at
 * @property string|null $verified_by
 * @property CarbonInterface|null $verified_at
 * @property string|null $verification_note
 * @property CarbonInterface|null $locked_at
 */
final class CountryFileDossier extends BaseEnterpriseModel
{
    protected $table = 'tp_country_file_dossiers';

    protected function casts(): array
    {
        return [
            'fiscal_year' => 'integer',
            'scope' => DossierScope::class,
            'status' => DossierStatus::class,
            'it_country_file' => 'array',
            'ch_estv_dossier' => 'array',
            'cost_base_reconciliation' => 'array',
            'benefit_test_evidence' => 'array',
            'generated_at' => 'datetime',
            'verified_at' => 'datetime',
            'locked_at' => 'datetime',
        ];
    }
}
