<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\WorkshopTireShop\Application\Commands\CheckInTireSetToHotelCommand;
use Modules\WorkshopTireShop\Application\Services\DepositDocuments;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Contracts\TireBinGateway;
use Modules\WorkshopTireShop\Domain\Enums\AlertSeverity;
use Modules\WorkshopTireShop\Domain\Enums\DepositStatus;
use Modules\WorkshopTireShop\Domain\Enums\SeasonType;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\Services\DepositCodeFormatter;
use Modules\WorkshopTireShop\Domain\Services\TreadDepthEvaluator;
use Modules\WorkshopTireShop\Domain\ValueObjects\BinSlot;
use Modules\WorkshopTireShop\Domain\ValueObjects\TreadAlert;
use Modules\WorkshopTireShop\Infrastructure\Persistence\SequenceGenerator;
use Modules\WorkshopTireShop\Models\StorageTariff;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\Vehicle;

/**
 * Checks a tire set into the hotel, in one transaction: the deposit code from the gap-safe sequence, a bin of the warehouse (the requested one or the next
 * free one), the structured tread warnings of the four wheels (below 1.6 mm danger; below 4.0 mm warning for winter and all season sets), then the four ZPL
 * labels and the HTML receipt of the customer.
 */
final readonly class CheckInTireSetToHotelHandler
{
    public const string NO_BIN_AVAILABLE = 'storage.no_bin_available';

    public function __construct(
        private TireBinGateway $bins,
        private SequenceGenerator $sequence,
        private DepositDocuments $documents,
        private Clock $clock,
    ) {
    }

    /**
     * @return array{deposit: TireDeposit, warnings: list<array<string, mixed>>, labels: list<array{position: string, position_code: string, zpl: string}>, receipt_html: string}
     */
    public function handle(CheckInTireSetToHotelCommand $command): array
    {
        $vehicle = Vehicle::query()->findOrFail($command->vehicleId);
        $season = SeasonType::from($command->seasonType);
        $evaluator = new TreadDepthEvaluator((float) config('workshop_tire_shop.tread.legal_minimum_mm', 1.6), (float) config('workshop_tire_shop.tread.winter_recommended_mm', 4.0));

        if ($command->storageFeeTariffId !== null) {
            StorageTariff::query()->findOrFail($command->storageFeeTariffId);
        }

        $deposit = DB::transaction(function () use ($command, $vehicle, $season, $evaluator): TireDeposit {
            $bin = $this->resolveBin($command, $season);
            $warnings = array_map(static fn (TreadAlert $alert): array => $alert->toArray(), $evaluator->evaluate($season, $command->treadDepths));

            if ($bin === null) {
                $warnings[] = ['code' => self::NO_BIN_AVAILABLE, 'severity' => AlertSeverity::WARNING->value];
            }

            $now = $this->clock->now();
            $number = $this->sequence->next('tire_deposit', $now->year);

            $deposit = new TireDeposit;
            $deposit->fill([
                'deposit_code' => DepositCodeFormatter::format((string) config('workshop_tire_shop.deposit.prefix', 'HG'), $now->year, $number, (int) config('workshop_tire_shop.deposit.sequence_padding', 5)),
                'vehicle_id' => (string) $vehicle->id,
                'customer_id' => $command->customerId ?? $vehicle->customer_id,
                'season_type' => $season->value,
                'tire_brand' => $command->tireBrand,
                'tire_model' => $command->tireModel,
                'tire_size' => $command->tireSize,
                'dot_code' => $command->dotCode,
                'tread_depth_fl_mm' => $command->treadDepths['fl'],
                'tread_depth_fr_mm' => $command->treadDepths['fr'],
                'tread_depth_rl_mm' => $command->treadDepths['rl'],
                'tread_depth_rr_mm' => $command->treadDepths['rr'],
                'with_rims' => $command->withRims,
                'rim_type' => $command->withRims ? $command->rimType : 'none',
                'rim_condition_notes' => $command->rimConditionNotes,
                'warehouse_location_bin_id' => $bin?->id,
                'bin_barcode' => $bin?->barcode,
                'storage_fee_tariff_id' => $command->storageFeeTariffId,
                'status' => DepositStatus::CHECKED_IN->value,
                'checked_in_at' => $now,
                'warnings_json' => $warnings,
                'notes' => $command->notes,
                'created_by' => $command->userId,
            ]);
            $deposit->save();

            return $deposit;
        });

        $deposit->refresh()->load(['vehicle', 'customer', 'tariff']);

        return [
            'deposit' => $deposit,
            'warnings' => $this->documents->warnings((array) $deposit->warnings_json, $command->locale),
            'labels' => $this->documents->labels($deposit, $command->locale),
            'receipt_html' => $this->documents->receipt($deposit, $command->locale),
        ];
    }

    private function resolveBin(CheckInTireSetToHotelCommand $command, SeasonType $season): ?BinSlot
    {
        if ($command->binId === null) {
            return $this->bins->allocate($season);
        }

        $bin = $this->bins->find($command->binId) ?? throw WorkshopTireShopException::because('bin_not_found', [], 404);

        if (! $this->bins->hasRoom($bin->id)) {
            throw WorkshopTireShopException::because('bin_full', ['bin' => $bin->barcode], 409);
        }

        return $bin;
    }
}
