<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Modules\InternationalTaxEngine\Application\Services\ExchangeRateService;
use Modules\InternationalTaxEngine\Application\Services\RuleRepository;
use Modules\InternationalTaxEngine\Application\Services\TaxTreatmentPresenter;
use Modules\InternationalTaxEngine\Application\Services\ThresholdTracker;
use Modules\InternationalTaxEngine\Domain\Contracts\VatRateCatalog;
use Modules\InternationalTaxEngine\Domain\Enums\BuyerType;
use Modules\InternationalTaxEngine\Domain\Enums\ProductTaxGroup;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\Services\CrossBorderStrategyResolver;
use Modules\InternationalTaxEngine\Domain\Services\DecisionMatrixEvaluator;
use Modules\InternationalTaxEngine\Domain\Services\EuCountries;
use Modules\InternationalTaxEngine\Domain\Services\Money;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;

/**
 * Runs the decision matrix for a line under the thresholds of the company on the supply date, hands the matched rule to the national strategy and
 * presents the result. A supply that is about to cross a threshold counts towards it, so the supply that exceeds EUR 10,000 / CHF 100,000 is already
 * under the OSS / mail-order regime.
 */
final readonly class DetermineLineTaxTreatmentHandler
{
    public function __construct(
        private RuleRepository $rules,
        private ThresholdTracker $thresholds,
        private DecisionMatrixEvaluator $evaluator,
        private CrossBorderStrategyResolver $strategies,
        private VatRateCatalog $catalog,
        private TaxTreatmentPresenter $presenter,
        private ExchangeRateService $rates,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(DetermineLineTaxTreatmentCommand $command): array
    {
        return $this->determine($command->input)->payload;
    }

    public function determine(TaxDeterminationInput $input): DeterminationOutcome
    {
        [$pendingEur, $pendingChf] = $this->pendingVolumes($input);
        $state = $this->thresholds->stateOn($input->supplyDate(), $pendingEur, $pendingChf, $input->ossThresholdExceeded, $input->mailOrderThresholdExceeded);

        $rules = $this->rules->active();

        if ($rules === []) {
            throw TaxEngineException::because('decision_matrix_empty', [], 409);
        }

        $match = $this->evaluator->evaluate($input, $rules, $state);
        $strategy = $this->strategies->for($input, $match);
        $treatment = $strategy->resolve($input, $match, $state, $this->catalog);

        return new DeterminationOutcome($input, $treatment, $state, $strategy->key(), $this->presenter->present($input, $treatment, $state, $strategy->key()));
    }

    /**
     * The supply itself counts towards the thresholds it feeds (EUR for the EU distance sales, CHF for the Swiss mail-order supplies). A currency without
     * a published rate leaves the supply out of the count instead of failing the simulation.
     *
     * @return array{0: int, 1: int}
     */
    private function pendingVolumes(TaxDeterminationInput $input): array
    {
        $net = Money::toMinor($input->netAmount);
        $eur = 0;
        $chf = 0;
        $counted = in_array($input->productGroup, [ProductTaxGroup::StandardGoods, ProductTaxGroup::FoodBooksReduced, ProductTaxGroup::DigitalServicesTbe], true);
        $goods = in_array($input->productGroup, [ProductTaxGroup::StandardGoods, ProductTaxGroup::FoodBooksReduced], true);

        try {
            if ($counted && $input->buyerType === BuyerType::B2cPrivateConsumer && $input->sellerCountry !== 'CH'
                && EuCountries::isMember($input->shipToCountry) && $input->shipToCountry !== $input->sellerCountry) {
                $eur = $this->rates->toEurMinor($net, $input->currency, $input->supplyDate());
            }

            if ($goods && $input->shipToCountry === 'CH' && $input->sellerCountry !== 'CH') {
                $chf = $this->rates->toChfMinor($net, $input->currency, $input->supplyDate());
            }
        } catch (TaxEngineException) {
            return [0, 0];
        }

        return [$eur, $chf];
    }
}
