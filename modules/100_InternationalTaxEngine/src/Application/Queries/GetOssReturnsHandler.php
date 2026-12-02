<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Queries;

use Illuminate\Database\Eloquent\Collection;
use Modules\InternationalTaxEngine\Models\OssReturn;

final readonly class GetOssReturnsHandler
{
    /**
     * @return Collection<int, OssReturn>
     */
    public function handle(GetOssReturnsQuery $query): Collection
    {
        $returns = OssReturn::query()->with('lines')->orderByDesc('quarter_period')->orderBy('regime_type');

        if ($query->returnId !== null) {
            $returns->whereKey($query->returnId);
        }

        if ($query->regimeType !== null) {
            $returns->where('regime_type', $query->regimeType);
        }

        if ($query->year !== null) {
            $returns->where('quarter_period', 'like', $query->year.'-Q%');
        }

        return $returns->get();
    }
}
