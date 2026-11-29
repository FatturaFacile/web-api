<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\ObligationStatus;
use Modules\StatisticalSurveys\Domain\Enums\Periodicity;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;

/**
 * StatisticalSurveyObligation aggregate root: one survey to be delivered to UST/BFS or ISTAT for a reference period, with its statutory deadline
 * (LStat / RS 431.01 for Switzerland, D.Lgs. 322/1989 and the National Statistical Program for Italy).
 *
 * @property string|null $legal_entity_id
 * @property Authority $authority
 * @property SurveyCode $survey_code
 * @property Periodicity $periodicity
 * @property int $reference_year
 * @property string $reference_period
 * @property CarbonInterface $mandatory_deadline
 * @property bool $is_sanctionable
 * @property ObligationStatus $status
 * @property string|null $notes
 */
final class Obligation extends BaseEnterpriseModel
{
    protected $table = 'stat_survey_obligations';

    protected function casts(): array
    {
        return [
            'authority' => Authority::class,
            'survey_code' => SurveyCode::class,
            'periodicity' => Periodicity::class,
            'status' => ObligationStatus::class,
            'reference_year' => 'integer',
            'mandatory_deadline' => 'date',
            'is_sanctionable' => 'boolean',
        ];
    }

    /**
     * @return HasMany<DeclarationRun, $this>
     */
    public function runs(): HasMany
    {
        return $this->hasMany(DeclarationRun::class, 'obligation_id')->orderByDesc('run_number');
    }
}
