<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

use Illuminate\Support\Collection;
use Modules\Treasury\Models\BankAccount;
use Modules\Treasury\Models\F24Delegation;
use Modules\Treasury\Models\F24DelegationLine;
use Modules\Treasury\Models\F24TaxCredit;
use Modules\Treasury\Services\IbanValidator;

/**
 * The formal checks of the Desktop Telematico that go beyond the layout of a single line: the compensation of credits
 * (the credit must exist and be sufficient, the yearly ceiling of the horizontal compensation, the compliance visto above
 * the VAT credit threshold), the sections that cannot show a negative balance and the debit account of the flow.
 *
 * Every problem is `{path, code, params}`; the code is translated through `treasury_flows.f24.issue.{code}`.
 */
final readonly class F24ComplianceChecker
{
    /** Yearly ceiling of the compensation of credits in the F24 (art. 34 L. 388/2000), in euro. */
    public const string YEARLY_COMPENSATION_CEILING = '2000000.00';

    /** VAT credit above which the compensation needs the compliance visto (art. 10 DL 78/2009), in euro. */
    public const string VAT_VISTO_THRESHOLD = '5000.00';

    public function __construct(private IbanValidator $ibans) {}

    /**
     * @param  Collection<int, F24DelegationLine>  $lines
     * @return list<array{path: string, code: string, params: array<string, string|int>}>
     */
    public function check(F24Delegation $delegation, Collection $lines, bool $forFlow): array
    {
        return [
            ...$this->negativeSections($lines),
            ...$this->credits($delegation, $lines),
            ...($forFlow ? $this->payerAccount($delegation) : []),
        ];
    }

    /**
     * The local tax section settles on its own: credits of other sections do not cover it and its balance cannot be
     * negative (an IMU credit is recovered with the next payment, not paid out).
     *
     * @param  Collection<int, F24DelegationLine>  $lines
     * @return list<array{path: string, code: string, params: array<string, string|int>}>
     */
    private function negativeSections(Collection $lines): array
    {
        $issues = [];

        foreach ([F24DelegationLine::SECTION_IMU] as $section) {
            $balance = '0.00';

            foreach ($lines->where('section', $section) as $line) {
                $balance = bcadd($balance, bcsub((string) $line->debit_amount, (string) $line->credit_amount, 2), 2);
            }

            if (bccomp($balance, '0', 2) === -1) {
                $issues[] = ['path' => 'lines', 'code' => 'section_negative', 'params' => ['section' => $section]];
            }
        }

        return $issues;
    }

    /**
     * @param  Collection<int, F24DelegationLine>  $lines
     * @return list<array{path: string, code: string, params: array<string, string|int>}>
     */
    private function credits(F24Delegation $delegation, Collection $lines): array
    {
        $issues = [];
        $creditLines = $lines->filter(fn (F24DelegationLine $line): bool => bccomp((string) $line->credit_amount, '0', 2) === 1)->values();
        $vatCredit = '0.00';
        $total = '0.00';

        foreach ($lines as $index => $line) {
            if (bccomp((string) $line->credit_amount, '0', 2) !== 1) {
                continue;
            }

            $total = bcadd($total, (string) $line->credit_amount, 2);
            $year = (string) ($line->reference_year ?? '');
            $register = F24TaxCredit::query()->where('tax_code', $line->tax_code)->where('reference_year', $year)->first();

            if ($register === null) {
                $issues[] = ['path' => "lines.{$index}.credit_amount", 'code' => 'credit_not_registered', 'params' => ['code' => (string) $line->tax_code, 'year' => $year]];
            } elseif (bccomp($this->requested($creditLines, (string) $line->tax_code, $year), $register->remaining(), 2) === 1) {
                $issues[] = ['path' => "lines.{$index}.credit_amount", 'code' => 'credit_exceeds_available', 'params' => ['code' => (string) $line->tax_code, 'year' => $year, 'available' => $register->remaining()]];
            }

            if ($line->section === F24DelegationLine::SECTION_ERARIO && $this->isVatCode((string) $line->tax_code)) {
                $vatCredit = bcadd($vatCredit, (string) $line->credit_amount, 2);
            }
        }

        if (bccomp($vatCredit, self::VAT_VISTO_THRESHOLD, 2) === 1 && ! $delegation->has_compliance_visto) {
            $issues[] = ['path' => 'has_compliance_visto', 'code' => 'visto_required', 'params' => ['threshold' => self::VAT_VISTO_THRESHOLD]];
        }

        if ($total !== '0.00') {
            $used = $this->usedInYear($delegation);

            if (bccomp(bcadd($used, $total, 2), self::YEARLY_COMPENSATION_CEILING, 2) === 1) {
                $issues[] = ['path' => 'lines', 'code' => 'compensation_ceiling', 'params' => ['ceiling' => self::YEARLY_COMPENSATION_CEILING, 'used' => $used]];
            }
        }

        return $issues;
    }

    /**
     * Credit asked in this form under the same code and year, counted once per code so two lines cannot each fit the
     * register on their own.
     *
     * @param  Collection<int, F24DelegationLine>  $creditLines
     */
    private function requested(Collection $creditLines, string $code, string $year): string
    {
        $sum = '0.00';

        foreach ($creditLines as $line) {
            if ($line->tax_code === $code && (string) ($line->reference_year ?? '') === $year) {
                $sum = bcadd($sum, (string) $line->credit_amount, 2);
            }
        }

        return $sum;
    }

    /**
     * Credits compensated by the other forms of the payment year that are filed or settled.
     */
    private function usedInYear(F24Delegation $delegation): string
    {
        $year = $delegation->payment_date->format('Y');
        $used = F24DelegationLine::query()
            ->join('f24_delegations as delegation', 'delegation.id', '=', 'f24_delegation_lines.f24_delegation_id')
            ->whereNull('delegation.deleted_at')
            ->whereNull('f24_delegation_lines.deleted_at')
            ->whereIn('delegation.status', [F24Delegation::GENERATED, F24Delegation::SUBMITTED, F24Delegation::SETTLED, F24Delegation::PAID])
            ->where('delegation.id', '!=', $delegation->id)
            ->whereBetween('delegation.payment_date', ["{$year}-01-01", "{$year}-12-31"])
            ->sum('f24_delegation_lines.credit_amount');

        return bcadd((string) $used, '0', 2);
    }

    private function isVatCode(string $code): bool
    {
        return preg_match('/^60\d{2}$/', $code) === 1;
    }

    /**
     * @return list<array{path: string, code: string, params: array<string, string|int>}>
     */
    private function payerAccount(F24Delegation $delegation): array
    {
        if (bccomp((string) $delegation->total_payable, '0', 2) === 0) {
            return [];
        }

        $account = $delegation->bank_account_id === null ? null : BankAccount::query()->find($delegation->bank_account_id);

        if ($account === null) {
            return [['path' => 'bank_account_id', 'code' => 'bank_account_required', 'params' => []]];
        }

        $iban = $this->ibans->normalize((string) $account->iban);

        if (! $this->ibans->isValid($iban)) {
            return [['path' => 'bank_account_id', 'code' => 'iban_invalid', 'params' => []]];
        }

        if (ItalianBankCoordinates::split($iban) === null) {
            return [['path' => 'bank_account_id', 'code' => 'iban_not_italian', 'params' => []]];
        }

        if (! ItalianBankCoordinates::hasValidCin($iban)) {
            return [['path' => 'bank_account_id', 'code' => 'cin_invalid', 'params' => []]];
        }

        return [];
    }
}
