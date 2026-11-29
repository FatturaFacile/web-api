<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Services;

use Illuminate\Support\Str;
use Modules\CuttingOptimizer\Models\RemnantLot;

/**
 * Barcode identifiers of reusable remnants: RM-<yymmdd>-<6 characters>, unique inside the company (Code128 friendly).
 */
final class RemnantBarcodeGenerator
{
    /**
     * @param  list<string>  $reserved  barcodes already handed out in the current batch
     */
    public function next(array $reserved = []): string
    {
        do {
            $code = 'RM-'.now()->format('ymd').'-'.strtoupper(Str::random(6));
        } while (in_array($code, $reserved, true) || RemnantLot::withTrashed()->where('barcode', $code)->exists());

        return $code;
    }
}
