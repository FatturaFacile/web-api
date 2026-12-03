<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Domain\Enums\TrafficLight;
use Modules\ConsignmentStock\Domain\Services\TrafficLightClassifier;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;

/** The lot positions with the 365-day traffic light: filtered list, oldest deadline first. */
final class LotPositionsQuery
{
    /**
     * @param  array<string, mixed>  $filters  agreement_id, direction, status, traffic_light, product_id
     */
    public function paginate(array $filters, int $perPage = 25): LengthAwarePaginator
    {
        return $this->builder($filters)->with(['agreement.partner', 'product'])->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<ConsignmentStockLotPosition>
     */
    public function builder(array $filters): Builder
    {
        $today = now()->startOfDay();

        return ConsignmentStockLotPosition::query()
            ->when(! empty($filters['agreement_id']), static fn (Builder $query) => $query->where('agreement_id', $filters['agreement_id']))
            ->when(! empty($filters['product_id']), static fn (Builder $query) => $query->where('product_id', $filters['product_id']))
            ->when(! empty($filters['status']), static fn (Builder $query) => $query->where('status', $filters['status']))
            ->when(! empty($filters['direction']), static fn (Builder $query) => $query->whereHas('agreement', static fn (Builder $agreement) => $agreement->where('direction', Direction::from((string) $filters['direction'])->value)))
            ->when(! empty($filters['traffic_light']), function (Builder $query) use ($filters, $today): void {
                $query->whereIn('status', LotStatus::openValues());

                match (TrafficLight::from((string) $filters['traffic_light'])) {
                    TrafficLight::Red => $query->whereDate('statutory_1year_deadline_date', '<=', $today->copy()->addDays(TrafficLightClassifier::RED_DAYS)->toDateString()),
                    TrafficLight::Amber => $query
                        ->whereDate('statutory_1year_deadline_date', '>', $today->copy()->addDays(TrafficLightClassifier::RED_DAYS)->toDateString())
                        ->whereDate('statutory_1year_deadline_date', '<=', $today->copy()->addDays(TrafficLightClassifier::AMBER_DAYS)->toDateString()),
                    TrafficLight::Green => $query->whereDate('statutory_1year_deadline_date', '>', $today->copy()->addDays(TrafficLightClassifier::AMBER_DAYS)->toDateString()),
                };
            })
            ->orderBy('statutory_1year_deadline_date')
            ->orderBy('id');
    }
}
