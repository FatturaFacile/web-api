<?php

declare(strict_types=1);

namespace App\Contracts;

use App\Support\Adr\AdrAssessment;

/**
 * ADR assessment of a load that is being consolidated or booked (cross-dock, dock appointment, transport order): the 1,000 point rule and the mixed loading
 * check of the goods. The platform and the logistics modules only know this contract; the dangerous goods module implements it, and a null implementation
 * answers "no dangerous goods" when that module is not installed.
 */
interface AdrLoadAssessor
{
    /**
     * @param  list<array{product_id: string, quantity: float|int|string, unit?: string|null}>  $items  products (not stock items) and the quantity moved in sales units
     */
    public function assess(array $items): AdrAssessment;
}
