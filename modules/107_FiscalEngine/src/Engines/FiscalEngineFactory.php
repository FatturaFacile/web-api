<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Engines;

use Modules\FiscalEngine\Contracts\FiscalEngineInterface;
use Modules\FiscalEngine\Exceptions\FiscalEngineException;

/**
 * Registry of the country engines: resolves the engine of a country code. A new country is a new engine registered in the provider.
 */
final class FiscalEngineFactory
{
    /**
     * @var array<string, FiscalEngineInterface>
     */
    private array $engines = [];

    /**
     * @param  iterable<FiscalEngineInterface>  $engines
     */
    public function __construct(iterable $engines = [])
    {
        foreach ($engines as $engine) {
            $this->register($engine);
        }
    }

    public function register(FiscalEngineInterface $engine): void
    {
        $this->engines[strtoupper($engine->country())] = $engine;
    }

    public function supports(string $country): bool
    {
        return isset($this->engines[strtoupper(trim($country))]);
    }

    /**
     * @throws FiscalEngineException unsupported_country
     */
    public function for(string $country): FiscalEngineInterface
    {
        $code = strtoupper(trim($country));

        return $this->engines[$code] ?? throw FiscalEngineException::because('unsupported_country', ['country' => $code]);
    }

    /**
     * @return list<string>
     */
    public function countries(): array
    {
        $countries = array_keys($this->engines);
        sort($countries);

        return $countries;
    }
}
