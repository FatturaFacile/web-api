<?php

declare(strict_types=1);

namespace App\Support\Adr;

use App\Contracts\AdrLoadAssessor;

/**
 * Default assessor: without the dangerous goods module nothing is classified, so no load carries dangerous goods.
 */
final class NullAdrLoadAssessor implements AdrLoadAssessor
{
    public function assess(array $items): AdrAssessment
    {
        return AdrAssessment::none();
    }
}
