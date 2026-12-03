<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Commands\RecordSecurityTransactionCommand;
use Modules\FxHedgingTreasury\Application\Commands\RevalueSecuritiesPortfolioCommand;
use Modules\FxHedgingTreasury\Application\Services\SecuritiesService;
use Modules\FxHedgingTreasury\Domain\Enums\SecurityTransactionType;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\ValueObjects\HoldingId;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\SecuritiesRepository;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Revalues the open positions: the market price (given, or the last one), the accrued coupon (rateo) at the date and the unrealised result. A price for
 * a position that does not exist is refused; nothing is changed in that case.
 */
final readonly class RevalueSecuritiesPortfolioHandler
{
    public function __construct(
        private SecuritiesRepository $repository,
        private SecuritiesService $service,
        private RecordSecurityTransactionHandler $transactions,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(RevalueSecuritiesPortfolioCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $holdings = $this->repository->open();
            $known = $holdings->pluck('id')->map(static fn (mixed $id): string => (string) $id)->all();
            $unknown = array_values(array_diff(array_keys($command->prices), $known));

            if ($unknown !== []) {
                throw FxHedgingException::because('holding_not_found', ['ids' => implode(', ', $unknown)], 404);
            }

            $revalued = 0;

            foreach ($holdings as $holding) {
                $id = (string) $holding->getKey();

                if ($command->recordYearEnd) {
                    $price = $command->prices[$id] ?? (string) $holding->current_market_price;
                    $this->transactions->handle(new RecordSecurityTransactionCommand(
                        HoldingId::fromString($id), SecurityTransactionType::YearEndValuation, $command->asOf, price: $price, notes: 'year_end_valuation', actorId: $command->actorId,
                    ));
                } else {
                    if (isset($command->prices[$id])) {
                        $holding->forceFill(['current_market_price' => Dec::round($command->prices[$id], 6), 'price_date' => $command->asOf->toDateString()])->save();
                    }

                    $this->service->refreshValuation($holding, $command->asOf);
                }

                $revalued++;
            }

            return ['revalued' => $revalued] + $this->service->overview($command->asOf);
        });
    }
}
