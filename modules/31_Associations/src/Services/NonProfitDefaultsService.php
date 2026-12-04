<?php

declare(strict_types=1);

namespace Modules\Associations\Services;

use Illuminate\Support\Facades\DB;
use Modules\Associations\Enums\FeeFrequency;
use Modules\Associations\Enums\FundType;
use Modules\Associations\Models\FamilyDiscount;
use Modules\Associations\Models\FeePlan;
use Modules\Associations\Models\FundProject;
use Modules\Associations\Models\MembershipType;
use Modules\Associations\Support\Money;

/**
 * Onboarding of a non-profit body: the five membership categories (active, youth, honorary, family, corporate sponsor) with their voting right, an annual fee
 * plan for every category the treasurer gave a price to, the discount of the family category, and optional templates of restricted funds. Idempotent: what exists
 * by code is left as it is. The names are written in the language of the request, from the dictionaries of the backend.
 */
final class NonProfitDefaultsService
{
    /**
     * Code => [has voting rights, is a fee-free category].
     *
     * @var array<string, array{0: bool, 1: bool}>
     */
    public const array Categories = [
        'ACTIVE' => [true, false],
        'YOUTH' => [true, false],
        'HONORARY' => [false, true],
        'FAMILY' => [true, false],
        'CORPORATE_SPONSOR' => [false, false],
    ];

    /**
     * Code => fund type.
     *
     * @var array<string, FundType>
     */
    public const array FundTemplates = [
        'EMERGENCY' => FundType::BoardDesignated,
        'BUILDING' => FundType::TemporarilyRestricted,
        'YOUTH_PROGRAMME' => FundType::TemporarilyRestricted,
    ];

    /**
     * @param  array{amounts?: array<string, string>, family_discount_percentage?: ?string, fund_templates?: bool}  $options
     * @return array{membership_types: int, fee_plans: int, family_discount: bool, funds: int}
     */
    public function apply(array $options = []): array
    {
        return DB::transaction(function () use ($options): array {
            $created = ['membership_types' => 0, 'fee_plans' => 0, 'family_discount' => false, 'funds' => 0];

            foreach (self::Categories as $code => [$voting, $feeFree]) {
                $plan = null;
                $amount = $feeFree ? null : ($options['amounts'][$code] ?? null);

                if ($amount !== null && Money::isPositive(Money::normalize($amount))) {
                    $plan = FeePlan::query()->where('code', $code.'_ANNUAL')->first();

                    if ($plan === null) {
                        $plan = FeePlan::create(['code' => $code.'_ANNUAL', 'name' => __('association_nonprofit.categories.'.strtolower($code)).' — '.__('association_nonprofit.annual_fee'), 'frequency' => FeeFrequency::Annual, 'amount' => Money::normalize($amount), 'tax_rate' => 0, 'is_active' => true]);
                        $created['fee_plans']++;
                    }
                }

                if (MembershipType::query()->where('code', $code)->doesntExist()) {
                    MembershipType::create(['code' => $code, 'name' => __('association_nonprofit.categories.'.strtolower($code)), 'fee_plan_id' => $plan?->id, 'requires_board_decision' => true, 'has_voting_rights' => $voting, 'is_active' => true]);
                    $created['membership_types']++;
                }
            }

            $percentage = $options['family_discount_percentage'] ?? null;

            if ($percentage !== null && (float) $percentage > 0 && FamilyDiscount::query()->where('from_position', 2)->doesntExist()) {
                FamilyDiscount::create(['name' => __('association_nonprofit.family_discount'), 'from_position' => 2, 'percentage' => $percentage, 'is_active' => true]);
                $created['family_discount'] = true;
            }

            if ($options['fund_templates'] ?? false) {
                foreach (self::FundTemplates as $code => $type) {
                    if (FundProject::query()->where('code', $code)->doesntExist()) {
                        FundProject::create(['code' => $code, 'name' => __('association_nonprofit.funds.'.strtolower($code)), 'fund_type' => $type, 'is_active' => true]);
                        $created['funds']++;
                    }
                }
            }

            return $created;
        });
    }
}
