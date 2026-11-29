<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Services;

use Modules\NotaryVertical\Domain\Enums\DueDiligenceStatus;
use Modules\NotaryVertical\Domain\Enums\RiskLevel;

/**
 * Anti money laundering score of a dossier (D.Lgs. 231/2007 in Italy, LRD / GwG in Switzerland): additive score from the risk factors found in the
 * customer due diligence (adeguata verifica). 0-29 low, 30-59 medium, 60 and above high; a high risk (or an unidentified beneficial owner of a company
 * party) requires the enhanced due diligence. The suspicious transaction report (SOS to the UIF, MROS in Switzerland) stays a decision of the notary.
 */
final class AmlAssessor
{
    public function __construct(private readonly float $cashLimit, private readonly int $enhancedScore) {}

    /**
     * @param  array{pep: bool, high_risk_country: bool, company_party: bool, beneficial_owner_identified: bool, cash_amount: float|int, deed_value: float|int, complex_structure: bool, identity_verified: bool}  $factors
     * @return array{score: int, level: string, status: string, reasons: list<string>}
     */
    public function assess(array $factors): array
    {
        $score = 0;
        $reasons = [];

        $add = static function (bool $condition, int $points, string $reason) use (&$score, &$reasons): void {
            if ($condition) {
                $score += $points;
                $reasons[] = $reason;
            }
        };

        $add($factors['pep'], 40, 'pep');
        $add($factors['high_risk_country'], 30, 'high_risk_country');
        $add($factors['company_party'] && ! $factors['beneficial_owner_identified'], 25, 'beneficial_owner_missing');
        $add((float) $factors['cash_amount'] > $this->cashLimit, 30, 'cash_above_limit');
        $add((float) $factors['cash_amount'] > 0 && (float) $factors['cash_amount'] <= $this->cashLimit, 5, 'cash_payment');
        $add($factors['complex_structure'], 15, 'complex_structure');
        $add((float) $factors['deed_value'] >= 1_000_000, 10, 'high_value');
        $add(! $factors['identity_verified'], 20, 'identity_not_verified');

        $score = min(100, $score);
        $level = $score >= $this->enhancedScore ? RiskLevel::HIGH : ($score >= 30 ? RiskLevel::MEDIUM : RiskLevel::LOW);
        $missing = $factors['company_party'] && ! $factors['beneficial_owner_identified'];

        $status = match (true) {
            $level === RiskLevel::HIGH => DueDiligenceStatus::ENHANCED_REQUIRED,
            $missing || ! $factors['identity_verified'] => DueDiligenceStatus::IN_PROGRESS,
            default => DueDiligenceStatus::COMPLETED,
        };

        return ['score' => $score, 'level' => $level->value, 'status' => $status->value, 'reasons' => $reasons];
    }
}
