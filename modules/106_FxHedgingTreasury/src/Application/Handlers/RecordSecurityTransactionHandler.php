<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Application\Commands\RecordSecurityTransactionCommand;
use Modules\FxHedgingTreasury\Application\Services\SecuritiesService;
use Modules\FxHedgingTreasury\Application\Services\TenantProfile;
use Modules\FxHedgingTreasury\Domain\Compliance\ComplianceStrategyResolver;
use Modules\FxHedgingTreasury\Domain\Enums\SecurityTransactionType;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Domain\Services\SecuritiesMath;
use Modules\FxHedgingTreasury\Infrastructure\Persistence\SecuritiesRepository;
use Modules\FxHedgingTreasury\Models\SecuritiesInvestmentPortfolio;
use Modules\FxHedgingTreasury\Models\SecuritiesTransaction;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Securities ledger. A purchase raises the position at the weighted average price; a sale realises the result against that average cost; a coupon is
 * income net of the withholding tax of the jurisdiction (Italy 12.5% on government bonds and 26% on other securities, Switzerland 35% Verrechnungssteuer);
 * a redemption closes the position at the redemption price; a year-end valuation sets the market price. The unrealised result and the accrued coupon
 * (rateo) of the position are recomputed after every movement.
 */
final readonly class RecordSecurityTransactionHandler
{
    public function __construct(
        private SecuritiesRepository $repository,
        private SecuritiesService $service,
        private TenantProfile $profile,
        private ComplianceStrategyResolver $strategies,
    ) {}

    /**
     * @return array{transaction: SecuritiesTransaction, holding: SecuritiesInvestmentPortfolio}
     *
     * @throws FxHedgingException
     */
    public function handle(RecordSecurityTransactionCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $holding = $this->repository->find($command->holdingId, lock: true);
            $fees = Dec::money($command->fees);
            $accrued = Dec::money($command->accruedInterest);

            $values = match ($command->type) {
                SecurityTransactionType::Buy => $this->buy($holding, $command, $fees, $accrued),
                SecurityTransactionType::Sell => $this->sell($holding, $command, $fees, $accrued),
                SecurityTransactionType::CouponReceipt => $this->coupon($holding, $command, $fees),
                SecurityTransactionType::MaturityRedemption => $this->redemption($holding, $command, $fees),
                SecurityTransactionType::YearEndValuation => $this->valuation($holding, $command),
            };

            $transaction = SecuritiesTransaction::query()->create(array_merge([
                'holding_id' => $holding->getKey(),
                'transaction_type' => $command->type->value,
                'trade_date' => $command->tradeDate->toDateString(),
                'fees' => $fees,
                'accrued_interest' => $accrued,
                'withholding_tax' => '0.00',
                'realized_pnl' => '0.00',
                'notes' => $command->notes,
                'created_by' => $command->actorId,
            ], $values));

            $holding->save();
            $this->service->refreshValuation($holding, $command->tradeDate);

            return ['transaction' => $transaction, 'holding' => $holding->refresh()];
        });
    }

    /**
     * @return array<string, string>
     */
    private function buy(SecuritiesInvestmentPortfolio $holding, RecordSecurityTransactionCommand $command, string $fees, string $accrued): array
    {
        [$quantity, $price] = $this->quantityAndPrice($command);
        $gross = SecuritiesMath::amount($holding->asset_class, $quantity, $price);

        $holding->average_purchase_price = SecuritiesMath::averagePrice((string) $holding->quantity_nominal, (string) $holding->average_purchase_price, $quantity, $price);
        $holding->quantity_nominal = Dec::round(Dec::add((string) $holding->quantity_nominal, $quantity), 4);
        $holding->purchase_date ??= $command->tradeDate;
        $holding->status = 'open';

        if ($holding->price_date === null || $holding->price_date->lessThanOrEqualTo($command->tradeDate)) {
            $holding->current_market_price = $price;
            $holding->price_date = $command->tradeDate;
        }

        return ['quantity' => $quantity, 'price' => $price, 'gross_amount' => $gross, 'net_amount' => Dec::money(Dec::neg(Dec::add(Dec::add($gross, $fees), $accrued)))];
    }

    /**
     * @return array<string, string>
     */
    private function sell(SecuritiesInvestmentPortfolio $holding, RecordSecurityTransactionCommand $command, string $fees, string $accrued): array
    {
        [$quantity, $price] = $this->quantityAndPrice($command);
        $this->assertHeld($holding, $quantity);

        $gross = SecuritiesMath::amount($holding->asset_class, $quantity, $price);
        $cost = SecuritiesMath::amount($holding->asset_class, $quantity, (string) $holding->average_purchase_price);
        $realized = Dec::money(Dec::sub(Dec::sub($gross, $fees), $cost));

        $this->reduce($holding, $quantity);
        $holding->realized_pnl = Dec::money(Dec::add((string) $holding->realized_pnl, $realized));
        $holding->income_received = Dec::money(Dec::add((string) $holding->income_received, $accrued));
        $holding->current_market_price = $price;
        $holding->price_date = $command->tradeDate;

        return ['quantity' => $quantity, 'price' => $price, 'gross_amount' => $gross, 'net_amount' => Dec::money(Dec::add(Dec::sub($gross, $fees), $accrued)), 'realized_pnl' => $realized];
    }

    /**
     * @return array<string, string>
     */
    private function coupon(SecuritiesInvestmentPortfolio $holding, RecordSecurityTransactionCommand $command, string $fees): array
    {
        if ($command->amount === null || ! Dec::isDecimal($command->amount) || ! Dec::isPositive($command->amount)) {
            throw FxHedgingException::because('coupon_amount_required');
        }

        $gross = Dec::money($command->amount);

        if (! Dec::isPositive((string) $holding->quantity_nominal)) {
            throw FxHedgingException::because('holding_closed');
        }

        $tax = $command->withholdingTax !== null
            ? Dec::money($command->withholdingTax)
            : ($this->strategies->supports($this->profile->jurisdiction())
                ? $this->strategies->forJurisdiction($this->profile->jurisdiction())->withholdingOnSecurityIncome($holding->asset_class, $gross)->amount
                : '0.00');

        $holding->income_received = Dec::money(Dec::add((string) $holding->income_received, $gross));

        return [
            'quantity' => (string) $holding->quantity_nominal, 'price' => '0', 'gross_amount' => $gross, 'withholding_tax' => $tax,
            'net_amount' => Dec::money(Dec::sub(Dec::sub($gross, $tax), $fees)),
        ];
    }

    /**
     * @return array<string, string>
     */
    private function redemption(SecuritiesInvestmentPortfolio $holding, RecordSecurityTransactionCommand $command, string $fees): array
    {
        $quantity = $command->quantity !== null ? Dec::round($command->quantity, 4) : (string) $holding->quantity_nominal;
        $this->assertHeld($holding, $quantity);

        $price = $command->price !== null ? Dec::round($command->price, 6) : (SecuritiesMath::isQuotedInPercent($holding->asset_class) ? '100.000000' : null);

        if ($price === null) {
            throw FxHedgingException::because('price_required');
        }

        $gross = SecuritiesMath::amount($holding->asset_class, $quantity, $price);
        $cost = SecuritiesMath::amount($holding->asset_class, $quantity, (string) $holding->average_purchase_price);
        $realized = Dec::money(Dec::sub(Dec::sub($gross, $fees), $cost));

        $this->reduce($holding, $quantity);
        $holding->realized_pnl = Dec::money(Dec::add((string) $holding->realized_pnl, $realized));
        $holding->current_market_price = $price;
        $holding->price_date = $command->tradeDate;

        return ['quantity' => $quantity, 'price' => $price, 'gross_amount' => $gross, 'net_amount' => Dec::money(Dec::sub($gross, $fees)), 'realized_pnl' => $realized];
    }

    /**
     * @return array<string, string>
     */
    private function valuation(SecuritiesInvestmentPortfolio $holding, RecordSecurityTransactionCommand $command): array
    {
        if ($command->price === null) {
            throw FxHedgingException::because('price_required');
        }

        $price = Dec::round($command->price, 6);
        $holding->current_market_price = $price;
        $holding->price_date = $command->tradeDate;

        return [
            'quantity' => (string) $holding->quantity_nominal, 'price' => $price,
            'gross_amount' => SecuritiesMath::amount($holding->asset_class, (string) $holding->quantity_nominal, $price), 'net_amount' => '0.00',
        ];
    }

    /**
     * @return array{0: string, 1: string}
     */
    private function quantityAndPrice(RecordSecurityTransactionCommand $command): array
    {
        if ($command->quantity === null || $command->price === null) {
            throw FxHedgingException::because('quantity_and_price_required');
        }

        $quantity = Dec::round($command->quantity, 4);
        $price = Dec::round($command->price, 6);

        if (! Dec::isPositive($quantity) || Dec::isNegative($price)) {
            throw FxHedgingException::because('quantity_and_price_required');
        }

        return [$quantity, $price];
    }

    private function assertHeld(SecuritiesInvestmentPortfolio $holding, string $quantity): void
    {
        if (! Dec::isPositive($quantity) || Dec::cmp($quantity, (string) $holding->quantity_nominal) > 0) {
            throw FxHedgingException::because('quantity_exceeds_holding', ['held' => (string) $holding->quantity_nominal]);
        }
    }

    private function reduce(SecuritiesInvestmentPortfolio $holding, string $quantity): void
    {
        $left = Dec::round(Dec::sub((string) $holding->quantity_nominal, $quantity), 4);
        $holding->quantity_nominal = $left;

        if (Dec::isZero($left)) {
            $holding->status = 'closed';
        }
    }
}
