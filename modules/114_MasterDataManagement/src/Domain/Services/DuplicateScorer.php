<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Services;

use Modules\MasterDataManagement\Domain\Enums\MatchReason;
use Modules\MasterDataManagement\Domain\ValueObjects\PartnerFingerprint;
use Modules\MasterDataManagement\Domain\ValueObjects\ScoredMatch;

/**
 * Weighted duplicate score between two partners. The strongest signal sets the base (same VAT/UID 100, same fiscal code 96, same IBAN 92, name
 * trigram similarity scaled to 88, phonetic equality 58, same phone 60, same company mailbox domain 40) and every further independent signal
 * adds a corroboration bonus, capped at 100. A name that is similar only by trigram below the configured floor is not a reason at all.
 */
final class DuplicateScorer
{
    public function __construct(
        private readonly float $trigramFloor = 0.45,
        private readonly float $corroborationBonus = 6.0,
    ) {}

    public function score(PartnerFingerprint $incoming, PartnerFingerprint $existing): ?ScoredMatch
    {
        $signals = [];

        if ($incoming->identifiers !== [] && array_intersect($incoming->identifiers, $existing->identifiers) !== []) {
            $signals[MatchReason::ExactVatMatch->value] = 100.0;
        }

        if ($incoming->taxCode !== null && $incoming->taxCode === $existing->taxCode) {
            $signals[MatchReason::ExactTaxCodeMatch->value] = 96.0;
        }

        if ($incoming->ibanIndex !== null && $incoming->ibanIndex === $existing->ibanIndex) {
            $signals[MatchReason::SameIban->value] = 92.0;
        }

        $nameSimilarity = TrigramSimilarity::between($incoming->normalizedName, $existing->normalizedName);
        if ($incoming->normalizedName !== '' && $incoming->normalizedName === $existing->normalizedName) {
            $nameSimilarity = 1.0;
        }
        if ($nameSimilarity >= $this->trigramFloor) {
            $signals[MatchReason::FuzzyNameTrigram->value] = round($nameSimilarity * 88.0, 2);
        }

        if ($incoming->phoneticCode !== '' && $incoming->phoneticCode === $existing->phoneticCode) {
            $signals[MatchReason::PhoneticMatch->value] = 58.0;
        }

        if ($incoming->phone !== null && $incoming->phone === $existing->phone) {
            $signals[MatchReason::SamePhoneOrDomain->value] = 60.0;
        } elseif ($incoming->emailDomain !== null && $incoming->emailDomain === $existing->emailDomain) {
            $signals[MatchReason::SamePhoneOrDomain->value] = 40.0;
        }

        if ($signals === []) {
            return null;
        }

        arsort($signals);
        $base = (float) reset($signals);
        $score = min(100.0, $base + $this->corroborationBonus * (count($signals) - 1));

        return new ScoredMatch(
            round($score, 2),
            array_map(static fn (string $reason): MatchReason => MatchReason::from($reason), array_keys($signals)),
            round($nameSimilarity, 4),
        );
    }
}
