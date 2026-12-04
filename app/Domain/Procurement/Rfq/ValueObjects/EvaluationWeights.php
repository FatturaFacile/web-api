<?php

declare(strict_types=1);

namespace App\Domain\Procurement\Rfq\ValueObjects;

use Modules\Procurement\Exceptions\ProcurementRuleViolation;

/**
 * Weighted scoring criteria for evaluating supplier bids. Must sum strictly to 100.
 * The payment terms weight is optional (defaults to 0) so existing three-criteria configurations stay valid.
 */
final readonly class EvaluationWeights
{
    public function __construct(
        public int $priceWeight,
        public int $leadTimeWeight,
        public int $supplierRatingWeight,
        public int $paymentTermsWeight = 0,
    ) {
        foreach ([$priceWeight, $leadTimeWeight, $supplierRatingWeight, $paymentTermsWeight] as $weight) {
            if ($weight < 0 || $weight > 100) {
                throw new ProcurementRuleViolation(__('rfq.evaluation_weights.range'), 'evaluation_weights');
            }
        }

        if (($priceWeight + $leadTimeWeight + $supplierRatingWeight + $paymentTermsWeight) !== 100) {
            throw new ProcurementRuleViolation(__('rfq.evaluation_weights.sum'), 'evaluation_weights');
        }
    }

    public static function default(): self
    {
        return new self(priceWeight: 60, leadTimeWeight: 25, supplierRatingWeight: 15);
    }

    /**
     * @param  array<string, mixed>|null  $data
     */
    public static function fromArray(?array $data): self
    {
        if ($data === null || $data === []) {
            return self::default();
        }

        return new self(
            priceWeight: (int) ($data['price_weight'] ?? 60),
            leadTimeWeight: (int) ($data['lead_time_weight'] ?? 25),
            supplierRatingWeight: (int) ($data['supplier_rating_weight'] ?? 15),
            paymentTermsWeight: (int) ($data['payment_terms_weight'] ?? 0),
        );
    }

    /**
     * @return array{price_weight: int, lead_time_weight: int, supplier_rating_weight: int, payment_terms_weight: int}
     */
    public function toArray(): array
    {
        return [
            'price_weight' => $this->priceWeight,
            'lead_time_weight' => $this->leadTimeWeight,
            'supplier_rating_weight' => $this->supplierRatingWeight,
            'payment_terms_weight' => $this->paymentTermsWeight,
        ];
    }
}
