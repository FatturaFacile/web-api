<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Strategies;

use Modules\CollectionRemittances\Domain\Enums\BatchType;
use Modules\CollectionRemittances\Domain\Exceptions\CollectionException;

/**
 * Picks the banking strategy by the country of the company and the batch type.
 */
final readonly class BankingCollectionStrategyResolver
{
    /** @var list<IBankingCollectionStrategy> */
    private array $strategies;

    public function __construct(?ItCbiRiBaSepaSddAssifactStrategy $italy = null, ?ChLsvPlusBddFactoringStrategy $switzerland = null)
    {
        $this->strategies = [$italy ?? new ItCbiRiBaSepaSddAssifactStrategy, $switzerland ?? new ChLsvPlusBddFactoringStrategy];
    }

    /**
     * @throws CollectionException unsupported_batch_for_country
     */
    public function resolve(string $country, BatchType $type): IBankingCollectionStrategy
    {
        $country = $this->normalize($country);

        foreach ($this->strategies as $strategy) {
            if ($strategy->country() === $country && $strategy->supports($type)) {
                return $strategy;
            }
        }

        throw CollectionException::because('unsupported_batch_for_country', ['country' => $country, 'type' => $type->value]);
    }

    /**
     * The strategy of a country that reads a return format.
     *
     * @throws CollectionException unsupported_return_format
     */
    public function resolveForFormat(string $country, string $format): IBankingCollectionStrategy
    {
        $country = $this->normalize($country);

        foreach ($this->strategies as $strategy) {
            if ($strategy->country() === $country && in_array($format, $strategy->returnFormats(), true)) {
                return $strategy;
            }
        }

        throw CollectionException::because('unsupported_return_format', ['format' => $format, 'country' => $country]);
    }

    /**
     * Batch types a country can generate.
     *
     * @return list<BatchType>
     */
    public function typesFor(string $country): array
    {
        $country = $this->normalize($country);
        $types = [];

        foreach (BatchType::cases() as $type) {
            foreach ($this->strategies as $strategy) {
                if ($strategy->country() === $country && $strategy->supports($type)) {
                    $types[] = $type;
                    break;
                }
            }
        }

        return $types;
    }

    private function normalize(string $country): string
    {
        $country = strtoupper($country);

        return $country === 'LI' ? 'CH' : $country;
    }
}
