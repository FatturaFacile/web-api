<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services\Views;

use Illuminate\Support\Collection;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsNonconformity;
use Modules\QualityMaintenance\Models\EightDReport;
use Modules\QualityMaintenance\Models\NcrDetail;

/**
 * A non-conformity of the quality module merged with its quality-maintenance details.
 */
final readonly class NcrView
{
    /**
     * @param  Collection<int, QmsCapaAction>  $capaActions
     * @param  Collection<int, EightDReport>  $eightDReports
     */
    public function __construct(
        public QmsNonconformity $ncr,
        public ?NcrDetail $detail,
        public string $effectiveStatus,
        public Collection $capaActions,
        public Collection $eightDReports,
        public ?string $inspectionNumber = null,
    ) {}
}
