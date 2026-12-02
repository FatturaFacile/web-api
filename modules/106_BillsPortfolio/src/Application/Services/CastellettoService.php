<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use Modules\BillsPortfolio\Domain\Enums\CastellettoLight;
use Modules\BillsPortfolio\Domain\Enums\ListStatus;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Models\BillDiscountList;
use Modules\BillsPortfolio\Models\BillDiscountListItem;
use Modules\Treasury\Models\BankAccount;

/**
 * The bank credit line for discount and SBF (castelletto): the ceiling is kept on the bank account (`fido_castelletto_sbf_sconto`), the utilisation is
 * derived from the effects that are with the bank on a discount or SBF list (the nominal for the discount, the advance for the SBF) until they are
 * collected or come back.
 */
final class CastellettoService
{
    public function bank(string $bankAccountId): BankAccount
    {
        return BankAccount::query()->find($bankAccountId) ?? throw PortfolioException::because('bank_account_not_found', [], 404);
    }

    public function ceiling(BankAccount $bank): string
    {
        return Money::norm($bank->getAttribute('fido_castelletto_sbf_sconto') ?? 0);
    }

    /**
     * What the open effects of the lists presented to the bank draw on the castelletto.
     */
    public function used(string $bankAccountId, ?string $exceptListId = null): string
    {
        $lists = BillDiscountList::query()
            ->where('company_bank_account_id', $bankAccountId)
            ->whereIn('status', [ListStatus::PRESENTATA->value, ListStatus::ACCREDITATA->value])
            ->when($exceptListId !== null, static fn ($query) => $query->where('id', '!=', $exceptListId))
            ->select('id');

        $sum = BillDiscountListItem::query()
            ->where('status', BillDiscountListItem::OPEN)
            ->whereNull('released_at')
            ->whereIn('bill_discount_list_id', $lists)
            ->sum('exposure_amount');

        return Money::norm($sum);
    }

    /**
     * @return array{bank_account_id: string, bank_name: string|null, iban: string|null, currency: string|null, ceiling_amount: string, used_amount: string, available_amount: string, utilization_percentage: float, traffic_light: string}
     */
    public function snapshot(BankAccount $bank, ?string $extra = null): array
    {
        $ceiling = $this->ceiling($bank);
        $used = Money::add($this->used((string) $bank->id), $extra ?? '0.00');
        $available = Money::sub($ceiling, $used);
        $percentage = Money::isPositive($ceiling) ? round((float) bcdiv(bcmul($used, '100', 6), $ceiling, 6), 1) : 0.0;

        return [
            'bank_account_id' => (string) $bank->id,
            'bank_name' => $bank->getAttribute('bank_name'),
            'iban' => $bank->getAttribute('iban'),
            'currency' => $bank->getAttribute('currency'),
            'ceiling_amount' => $ceiling,
            'used_amount' => $used,
            'available_amount' => Money::isPositive($available) ? $available : '0.00',
            'utilization_percentage' => $percentage,
            'traffic_light' => CastellettoLight::forPercentage($percentage)->value,
        ];
    }

    /**
     * The castelletto of every bank account of the company.
     *
     * @return list<array<string, mixed>>
     */
    public function dashboard(): array
    {
        return BankAccount::query()->orderBy('bank_name')->get()->map(fn (BankAccount $bank): array => $this->snapshot($bank))->all();
    }

    /**
     * @return array<string, mixed>
     */
    public function setCeiling(string $bankAccountId, string $amount): array
    {
        $bank = $this->bank($bankAccountId);
        $amount = Money::norm($amount);
        $used = $this->used($bankAccountId);

        if (Money::compare($amount, $used) < 0) {
            throw PortfolioException::because('ceiling_below_utilization', ['used' => $used]);
        }

        $bank->forceFill(['fido_castelletto_sbf_sconto' => $amount])->save();

        return $this->snapshot($bank->refresh());
    }

    /**
     * A discount or SBF presentation must fit in the free castelletto of the bank.
     *
     * @throws PortfolioException castelletto_exceeded
     */
    public function assertCapacity(string $bankAccountId, string $exposure, ?string $exceptListId = null): void
    {
        $bank = $this->bank($bankAccountId);
        $available = Money::sub($this->ceiling($bank), $this->used($bankAccountId, $exceptListId));

        if (Money::compare($exposure, $available) > 0) {
            throw PortfolioException::because('castelletto_exceeded', ['available' => Money::isPositive($available) ? $available : '0.00', 'requested' => $exposure]);
        }
    }
}
