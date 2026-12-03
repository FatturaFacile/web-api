<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Services;

use Modules\DigitalPreservation\Domain\ValueObjects\Sha256Hash;

/**
 * SHA-256 leaf hashes and the Merkle root over the files of a batch. An odd node is paired with itself. The root of an
 * empty batch is the hash of the empty string.
 */
final class MerkleTreeHasher
{
    /**
     * Hash of one file.
     */
    public function leaf(string $content): string
    {
        return Sha256Hash::ofContent($content)->hex;
    }

    /**
     * Merkle root over leaf digests (hexadecimal), in the given order.
     *
     * @param  list<string>  $leafHashes
     */
    public function root(array $leafHashes): string
    {
        if ($leafHashes === []) {
            return Sha256Hash::ofContent('')->hex;
        }

        $level = array_map(static fn (string $hex): string => Sha256Hash::fromHex($hex)->binary(), $leafHashes);

        while (count($level) > 1) {
            $next = [];

            for ($i = 0, $n = count($level); $i < $n; $i += 2) {
                $next[] = hash('sha256', $level[$i].($level[$i + 1] ?? $level[$i]), true);
            }

            $level = $next;
        }

        return bin2hex($level[0]);
    }

    /**
     * Inclusion proof (audit path) of one leaf: the sibling hash at every level, bottom-up, with the side it sits on. An
     * odd node is its own sibling (right side), exactly as in {@see root()}.
     *
     * @param  list<string>  $leafHashes
     * @return list<array{position: 'left'|'right', hash: string}>
     */
    public function proof(array $leafHashes, int $index): array
    {
        if ($index < 0 || $index >= count($leafHashes)) {
            throw new \OutOfBoundsException('The leaf index is outside the tree.');
        }

        $level = array_map(static fn (string $hex): string => Sha256Hash::fromHex($hex)->binary(), array_values($leafHashes));
        $path = [];

        while (count($level) > 1) {
            $isRight = $index % 2 === 1;
            $siblingIndex = $isRight ? $index - 1 : $index + 1;
            $path[] = ['position' => $isRight ? 'left' : 'right', 'hash' => bin2hex($level[$siblingIndex] ?? $level[$index])];

            $next = [];

            for ($i = 0, $n = count($level); $i < $n; $i += 2) {
                $next[] = hash('sha256', $level[$i].($level[$i + 1] ?? $level[$i]), true);
            }

            $level = $next;
            $index = intdiv($index, 2);
        }

        return $path;
    }

    /**
     * Whether a leaf and its audit path lead to the expected root.
     *
     * @param  list<array{position: 'left'|'right', hash: string}>  $proof
     */
    public function verifyProof(string $leafHash, array $proof, string $expectedRoot): bool
    {
        $node = Sha256Hash::fromHex($leafHash)->binary();

        foreach ($proof as $step) {
            $sibling = Sha256Hash::fromHex($step['hash'])->binary();
            $node = hash('sha256', $step['position'] === 'left' ? $sibling.$node : $node.$sibling, true);
        }

        return hash_equals(strtolower($expectedRoot), bin2hex($node));
    }

    /**
     * Whether the leaves still produce the expected root.
     *
     * @param  list<string>  $leafHashes
     */
    public function verify(array $leafHashes, string $expectedRoot): bool
    {
        return hash_equals(strtolower($expectedRoot), $this->root($leafHashes));
    }
}
