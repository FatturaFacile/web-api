<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\ValueObjects;

use Modules\CertifiedMailNlpGateway\Domain\Enums\ActCategory;
use Modules\CertifiedMailNlpGateway\Domain\Enums\Jurisdiction;

/**
 * Semantic reading of a certified message: language, kind of act, the entities named in it and the terms it sets.
 */
final readonly class NlpAnalysis
{
    /**
     * @param  list<string>  $taxIds  every fiscal code, VAT number and UID found, normalized
     * @param  list<string>  $ibans
     * @param  list<DeadlineClause>  $clauses
     * @param  list<string>  $matchedTerms  the lexicon entries that decided the category
     */
    public function __construct(
        public string $language,
        public Jurisdiction $jurisdiction,
        public ActCategory $category,
        public float $confidence,
        public ?string $authority,
        public ?string $taxId,
        public array $taxIds,
        public array $ibans,
        public ?string $caseReference,
        public ?string $amount,
        public ?string $currency,
        public string $summary,
        public array $clauses,
        public array $matchedTerms = [],
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'language' => $this->language, 'jurisdiction' => $this->jurisdiction->value, 'category' => $this->category->value, 'confidence' => $this->confidence,
            'authority' => $this->authority, 'tax_id' => $this->taxId, 'tax_ids' => $this->taxIds, 'ibans' => $this->ibans, 'case_reference' => $this->caseReference,
            'amount' => $this->amount, 'currency' => $this->currency, 'matched_terms' => $this->matchedTerms,
            'clauses' => array_map(static fn (DeadlineClause $clause): array => $clause->toArray(), $this->clauses),
        ];
    }
}
