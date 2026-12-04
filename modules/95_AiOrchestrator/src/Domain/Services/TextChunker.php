<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Services;

/**
 * Cuts a business text into chunks for embedding: paragraphs are kept together up to the chunk size, a paragraph longer than the size is
 * cut in windows that overlap, so a sentence at a boundary is found by the similarity search from both sides.
 */
final readonly class TextChunker
{
    public function __construct(private int $chunkChars = 1200, private int $overlapChars = 150) {}

    /**
     * @return list<string>
     */
    public function chunk(string $text): array
    {
        $text = trim((string) preg_replace("/\r\n?/", "\n", $text));

        if ($text === '') {
            return [];
        }

        $size = max(200, $this->chunkChars);
        $overlap = max(0, min($this->overlapChars, intdiv($size, 2)));
        $chunks = [];
        $current = '';

        foreach (preg_split('/\n{2,}/', $text) ?: [] as $paragraph) {
            $paragraph = trim($paragraph);

            if ($paragraph === '') {
                continue;
            }

            if (mb_strlen($paragraph) > $size) {
                if ($current !== '') {
                    $chunks[] = $current;
                    $current = '';
                }

                foreach ($this->windows($paragraph, $size, $overlap) as $window) {
                    $chunks[] = $window;
                }

                continue;
            }

            if ($current !== '' && mb_strlen($current) + 2 + mb_strlen($paragraph) > $size) {
                $chunks[] = $current;
                $current = $paragraph;

                continue;
            }

            $current = $current === '' ? $paragraph : $current."\n\n".$paragraph;
        }

        if ($current !== '') {
            $chunks[] = $current;
        }

        return $chunks;
    }

    /**
     * @return list<string>
     */
    private function windows(string $text, int $size, int $overlap): array
    {
        $length = mb_strlen($text);
        $step = max(1, $size - $overlap);
        $windows = [];

        for ($start = 0; $start < $length; $start += $step) {
            $windows[] = trim(mb_substr($text, $start, $size));

            if ($start + $size >= $length) {
                break;
            }
        }

        return array_values(array_filter($windows, static fn (string $window): bool => $window !== ''));
    }
}
